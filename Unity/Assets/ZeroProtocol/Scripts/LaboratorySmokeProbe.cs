#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEngine;
namespace ZeroProtocol {
    public sealed class LaboratorySmokeProbe:MonoBehaviour {
        bool failed,done;float began;
        bool Check(bool value,string name){if(value)Debug.Log("LAB_CHECK_PASS: "+name);else{failed=true;Debug.LogError("LAB_CHECK_FAIL: "+name);}return value;}
        void Update(){if(!done&&Time.realtimeSinceStartup-began>30){done=true;Debug.LogError("LAB_TIMEOUT");UnityEditor.EditorApplication.Exit(3);}}
        IEnumerator Start(){began=Time.realtimeSinceStartup;yield return new WaitForSecondsRealtime(1);
            var g=GameSession.Instance;var drawer=FindFirstObjectByType<DrawerController>();var fan=FindFirstObjectByType<FanMotor>();var cooling=FindFirstObjectByType<CoolingFeedback>();var player=FindFirstObjectByType<PlayerController>();
            g.StartMission();Check(!drawer.contents.activeSelf,"closed drawer hides fuse");
            var start=drawer.drawer.position;drawer.Use(g);yield return new WaitForSeconds(.7f);
            Check(Vector3.Distance(start,drawer.drawer.position)>.44f&&Vector3.Distance(start,drawer.drawer.position)<.46f,"imported drawer moves 0.45m in under 0.7s despite FBX scale");
            player.RestorePose(new Vector3(-2.5f,.03f,5.8f),Vector3.zero,0,true);yield return new WaitForFixedUpdate();
            var fuse=drawer.contents.GetComponent<PickupItem>();Vector3 direction=fuse.transform.position-player.view.transform.position;Physics.SyncTransforms();
            bool hitFuse=Physics.Raycast(player.view.transform.position,direction.normalized,out var hit,3,~0,QueryTriggerInteraction.Ignore)&&hit.collider.GetComponentInParent<PickupItem>()==fuse;
            Debug.Log("LAB_FUSE_RAY: first="+(hit.collider?hit.collider.name:"none")+" origin="+player.view.transform.position+" target="+fuse.transform.position);
            Check(hitFuse,"fuse reachable by real player camera ray over open drawer");
            if(hitFuse)fuse.Use(g);Check(g.Has("FUSE")&&fuse.Collected,"visible fuse pickup updates inventory");
            drawer.Use(g);yield return new WaitForSeconds(.6f);drawer.Use(g);yield return new WaitForSeconds(.6f);Check(!drawer.contents.activeSelf,"collected fuse stays absent after drawer cycle");
            if(!g.Has("FUSE")){done=true;UnityEditor.EditorApplication.Exit(2);yield break;}
            for(int i=0;i<9;i++)for(int n=0;n<4&&g.Circuit.Masks[i]!=CircuitPuzzle.Solution[i];n++)g.Circuit.Rotate(i);g.RestorePower();g.SubmitCode("7319");
            Quaternion original=fan.rotor.localRotation;Vector3 center=fan.rotor.position;fan.Use(g);yield return new WaitForSeconds(.2f);
            Check(Quaternion.Angle(original,fan.rotor.localRotation)>10&&Vector3.Distance(center,fan.rotor.position)<.001f,"imported rotor spins around fixed pivot");
            var blade=fan.rotor.GetComponentsInChildren<Transform>().First(t=>t.name.StartsWith("Blade_"));float plane=Vector3.Dot(blade.position-center,fan.transform.forward);yield return new WaitForSeconds(.2f);
            Check(Mathf.Abs(Vector3.Dot(blade.position-center,fan.transform.forward)-plane)<.001f,"blade rotation remains in correct fan plane");
            fan.Use(g);original=fan.rotor.localRotation;yield return new WaitForSeconds(.2f);Check(Quaternion.Angle(original,fan.rotor.localRotation)<.01f,"fan stops on toggle");
            fan.Use(g);cooling.Use(g);yield return new WaitForSeconds(.2f);Check(g.FanOn&&g.Cooling&&cooling.steam.isPlaying,"cooling particles follow running equipment");
            fan.Use(g);yield return null;Check(!g.Cooling&&!cooling.steam.isPlaying,"stopping fan disables coolant particles");
            var lamp=FindFirstObjectByType<LampSwitch>();bool before=lamp.lamp.enabled;lamp.Use(g);Check(lamp.lamp.enabled!=before,"real lamp switch drives light");
            done=true;Debug.Log(failed?"LAB_SMOKE_FAIL":"LAB_SMOKE_PASS: real FBX interaction fixtures; not manual full playthrough.");UnityEditor.EditorApplication.Exit(failed?2:0);
        }
    }
}
#endif
