#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
namespace ZeroProtocol {
    public sealed class RobotSmokeProbe:MonoBehaviour {
        bool failed,done;float began;
        bool Check(bool ok,string label){if(ok)Debug.Log("ROBOT_CHECK_PASS: "+label);else{failed=true;Debug.LogError("ROBOT_CHECK_FAIL: "+label);}return ok;}
        void Update(){if(!done&&Time.realtimeSinceStartup-began>65){Debug.LogError("ROBOT_SMOKE_TIMEOUT");UnityEditor.EditorApplication.Exit(3);done=true;}}
        IEnumerator Start(){
            began=Time.realtimeSinceStartup;yield return new WaitForSecondsRealtime(1);
            var g=GameSession.Instance;var r=FindFirstObjectByType<PatrolRobot>();var p=FindFirstObjectByType<PlayerController>();
            g.StartMission();p.RestorePose(new Vector3(-5,0,6),Vector3.zero,0,true);
            yield return new WaitForSeconds(.2f);Check(r.State==PatrolRobot.Mode.Dormant,"no power keeps robot dormant");
            g.Pick("FUSE");for(int i=0;i<9;i++)for(int n=0;n<4&&g.Circuit.Masks[i]!=CircuitPuzzle.Solution[i];n++)g.Circuit.Rotate(i);g.RestorePower();
            yield return new WaitForSeconds(4.3f);Check(r.State==PatrolRobot.Mode.Patrol,"power starts patrol after warning delay");
            var old=r.transform.position;yield return new WaitForSeconds(2);Check(Vector3.Distance(old,r.transform.position)>.2f,"patrol moves through scene");
            var route=new PatrolNavigation().Route(new Vector3(-8,0,13),new Vector3(-8,0,16));
            Check(route.Count>0&&route.All(PatrolNavigation.Clear)&&route.Any(v=>v.z>=13.8f&&v.z<=14.2f&&Mathf.Abs(v.x+5)<.6f),"navigation routes through open doorway instead of wall");
            r.transform.SetPositionAndRotation(new Vector3(-8,0,13),Quaternion.identity);p.RestorePose(new Vector3(-8,0,15),Vector3.zero,0,true);Physics.SyncTransforms();
            Check(!r.CanSeePlayer(),"solid partition blocks detection");
            p.RestorePose(new Vector3(-8,0,10),Vector3.zero,0,true);Physics.SyncTransforms();Check(!r.CanSeePlayer(),"target behind scanner is outside patrol view");
            r.transform.SetPositionAndRotation(new Vector3(-5,0,10),Quaternion.identity);p.RestorePose(new Vector3(-5,0,13),Vector3.zero,0,true);Physics.SyncTransforms();Check(r.CanSeePlayer(),"clear front view detects player");
            yield return new WaitForSeconds(.25f);Check(r.State==PatrolRobot.Mode.Alert&&r.Suspicion<1,"warning precedes chase");
            g.SetModal("Pause");var suspicion=r.Suspicion;var pos=r.transform.position;yield return new WaitForSecondsRealtime(.3f);
            Check(r.Suspicion==suspicion&&r.transform.position==pos,"pause freezes detection and motion");
            string slot=Path.GetFullPath(Path.Combine(Application.dataPath,"../ReviewEvidence/robot-save.json"));Check(!g.SaveMission(slot),"save rejected during threat");
            g.SetModal("Inventory");yield return new WaitForSeconds(.3f);Check(r.Suspicion==suspicion,"reading inventory does not advance threat");g.SetModal("");
            float until=Time.time+3;while(r.State!=PatrolRobot.Mode.Chase&&Time.time<until)yield return null;
            Check(r.State==PatrolRobot.Mode.Chase,"sustained exposure starts chase");
            p.RestorePose(new Vector3(-5,0,6),Vector3.zero,0,true);yield return new WaitForSeconds(2.3f);Check(r.State==PatrolRobot.Mode.Search,"lost target starts bounded search");
            yield return new WaitForSeconds(6.1f);Check(r.State==PatrolRobot.Mode.Return||r.State==PatrolRobot.Mode.Patrol,"search ends and robot returns");
            g.SetModal("Pause");Check(g.SaveMission(slot),"safe state can save");
            Check(SaveStore.Read(slot,g.CaptureSave().scene,out var save,out _)&&save.robots.Length==1&&save.robots[0].state==(int)r.State,"robot state serialized");
            var snap=r.Capture();r.transform.position=Vector3.zero;r.Restore(snap);Check(Vector3.Distance(r.transform.position,snap.position)<.001f&&r.State==(PatrolRobot.Mode)snap.state,"robot pose and state restore");
            // Reset only this fixture to test an actual warning -> chase -> contact -> cooldown sequence.
            snap.position=new Vector3(-5,0,10);snap.rotation=Vector3.zero;snap.state=(int)PatrolRobot.Mode.Patrol;snap.suspicion=0;snap.stateTime=0;r.Restore(snap);
            p.RestorePose(new Vector3(-5,0,11.2f),Vector3.zero,0,true);g.SetModal("");float timeBefore=g.Remaining;until=Time.time+6;
            while(r.State!=PatrolRobot.Mode.Cooldown&&Time.time<until)yield return null;
            Check(r.State==PatrolRobot.Mode.Cooldown&&timeBefore-g.Remaining>=20&&timeBefore-g.Remaining<27,"contact costs 20 seconds then gives recovery window");
            timeBefore=g.Remaining;pos=r.transform.position;yield return new WaitForSeconds(2);
            Check(r.State==PatrolRobot.Mode.Cooldown&&timeBefore-g.Remaining<3&&r.transform.position==pos,"cooldown prevents repeated contact penalties");
            Check(r.GetComponentsInChildren<Collider>().All(c=>c.isTrigger),"robot cannot physically block doorway");
            done=true;Debug.Log(failed?"ROBOT_SMOKE_FAIL":"ROBOT_SMOKE_PASS: scripted fixtures in real Play; manual stealth route and final art still pending.");UnityEditor.EditorApplication.Exit(failed?2:0);
        }
    }
}
#endif
