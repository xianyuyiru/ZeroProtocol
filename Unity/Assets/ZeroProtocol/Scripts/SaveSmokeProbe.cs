#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ZeroProtocol {
    // Independent processes use a project-local test slot, never the player's save.
    public sealed class SaveSmokeProbe:MonoBehaviour {
        float start;int step;GameSession old;
        string Slot=>Path.GetFullPath(Path.Combine(Application.dataPath,"../ReviewEvidence/save-smoke.json"));
        T[] All<T>() where T:UnityEngine.Object=>FindObjectsByType<T>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        void Start(){DontDestroyOnLoad(gameObject);start=Time.realtimeSinceStartup;}
        static void Check(bool value,string message){if(!value)throw new Exception(message);Debug.Log("SAVE_CHECK_PASS: "+message);}
        void Update(){try{
            if(Time.realtimeSinceStartup-start>40)throw new Exception("Save test timed out");
            var g=GameSession.Instance;if(!g||Time.realtimeSinceStartup-start<1)return;
            bool read=Environment.GetCommandLineArgs().Contains("-zpSaveRead");
            if(step==0&&!read){
                g.StartMission();var drawer=All<DrawerController>().First();drawer.Use(g);
                All<PickupItem>().Single(o=>o.itemId=="FUSE").Use(g);
                for(int i=0;i<9;i++)for(int n=0;n<4&&g.Circuit.Masks[i]!=CircuitPuzzle.Solution[i];n++)g.Circuit.Rotate(i);
                g.RestorePower();g.SubmitCode("7319");g.ToggleFan();g.ToggleCooling();
                All<PickupItem>().Single(o=>o.itemId=="KEYCARD").Use(g);g.ReadCard();g.PressPlate();g.Pick("ARCHIVE");
                All<ExitDoor>().First().Request(g);All<LampSwitch>().First().Restore(false);
                All<PlayerController>().Single().RestorePose(new Vector3(-5,.1f,11),new Vector3(0,180,0),-15,false);
                var cart=All<Rigidbody>().Single(o=>o.CompareTag("ToolCart"));cart.position+=Vector3.right*.3f;
                foreach(var robot in All<PatrolRobot>()){var state=robot.Capture();state.position=new Vector3(-3,0,16);state.rotation=new Vector3(0,135,0);state.state=(int)PatrolRobot.Mode.Patrol;state.waypoint=2;state.startup=10;robot.Restore(state);}
                g.SetModal("Pause");Check(g.SaveMission(Slot),"write real file");Check(g.SaveMission(Slot),"atomic overwrite");Check(File.Exists(Slot+".bak"),"backup retained");
                Check(SaveStore.Read(Slot,g.CaptureSave().scene,out var saved,out var error),"read written JSON: "+error);
                string corrupt=Slot+".corrupt";File.WriteAllText(corrupt,"{broken");Check(!SaveStore.Read(corrupt,saved.scene,out _,out _),"malformed JSON rejected");
                saved.cooling=true;saved.fan=false;Check(!SaveStore.Write(saved,Slot+".invalid",out _),"inconsistent progress rejected");
                Debug.Log("SAVE_WRITE_PASS: fixture saved; next process must restore it.");step=9;UnityEditor.EditorApplication.Exit(0);
            }else if(step==0&&read){
                string corrupt=Slot+".corrupt";Check(!g.ContinueMission(corrupt)&&g.State==GameSession.Phase.Menu,"corrupt save leaves menu usable");
                old=g;Check(g.ContinueMission(Slot),"continue accepted persisted file");step=1;
            }else if(step==1&&g!=old&&g.State==GameSession.Phase.Playing){
                Check(g.Modal=="Pause"&&Time.timeScale==0,"load resumes safely paused");
                Check(g.Ready&&g.Secret&&!g.Bypass&&!g.Has("FUSE")&&g.Has("KEYCARD"),"mission flags and consumed inventory");
                Check(g.Circuit.IsSolved()&&g.Remaining>890,"circuit and timer");
                var data=g.CaptureSave();SaveStore.Read(Slot,data.scene,out var saved,out _);
                Debug.Log("SAVE_POSE: actual="+data.playerPosition+" saved="+saved.playerPosition+" pitch="+data.pitch+" flashlight="+data.flashlight);
                Check(Vector3.Distance(data.playerPosition,saved.playerPosition)<.01f&&Mathf.Abs(data.pitch+15)<.01f&&!data.flashlight,"player pose and flashlight");
                Check(data.pickups.All(o=>o.active==saved.pickups.Single(v=>v.key==o.key).active),"pickup collection restored");
                Check(data.drawers.All(o=>o.active==saved.drawers.Single(v=>v.key==o.key).active),"drawer restored");
                Check(data.lamps.All(o=>o.active==saved.lamps.Single(v=>v.key==o.key).active),"lamp restored");
                Check(data.carts.All(o=>Vector3.Distance(o.position,saved.carts.Single(v=>v.key==o.key).position)<.01f),"cart pose restored");
                Check(data.robots.Length==1&&data.robots.All(o=>{var v=saved.robots.Single(r=>r.key==o.key);return Vector3.Distance(o.position,v.position)<.01f&&o.state==v.state&&o.waypoint==v.waypoint&&o.startup==v.startup;}),"robot pose patrol progress and activation timer restored across processes");
                Check(All<ExitDoor>().First().Opened,"exit door restored open");
                Check(g.mainLights.All(o=>!o||o.enabled)&&g.emergencyLights.All(o=>!o||!o.enabled),"power lighting restored");
                g.SetModal("");g.TryEscape();Check(g.State==GameSession.Phase.Ending&&g.Ending.StartsWith("S /"),"restored game can reach S ending");
                Debug.Log("SAVE_READ_PASS: independent Unity process restored persistent slot. Fixture test, not manual full playthrough.");step=9;UnityEditor.EditorApplication.Exit(0);
            }
        }catch(Exception e){Debug.LogError(e);step=9;UnityEditor.EditorApplication.Exit(2);}}
    }
}
#endif
