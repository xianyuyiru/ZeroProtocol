using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ZeroProtocol {
    public sealed partial class GameSession {
        static MissionSave pendingSave;
        public string SaveMessage {get;private set;}="";
        static T[] All<T>() where T:Component=>FindObjectsByType<T>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(o=>o.gameObject.scene==SceneManager.GetActiveScene()).ToArray();
        static SavedObject Value(Component c,bool active)=>new SavedObject{key=SaveStore.Key(c.transform),active=active,position=c.transform.position,rotation=c.transform.eulerAngles};
        public MissionSave CaptureSave(){
            var p=All<PlayerController>().Single();
            return new MissionSave{
                format="ZeroProtocolMission",version=2,scene=SceneManager.GetActiveScene().path,savedUtc=DateTime.UtcNow.ToString("o"),
                remaining=Remaining,power=Power,authorized=Authorized,fan=FanOn,cooling=Cooling,card=CardAccepted,pressure=Pressure,bypass=Bypass,secret=Secret,
                items=items.ToArray(),circuit=(int[])Circuit.Masks.Clone(),playerPosition=p.transform.position,playerRotation=p.transform.eulerAngles,pitch=p.Pitch,flashlight=p.flashlight&&p.flashlight.enabled,
                pickups=All<PickupItem>().Select(o=>Value(o,o.Collected)).ToArray(),drawers=All<DrawerController>().Select(o=>Value(o,o.IsOpen)).ToArray(),
                lamps=All<LampSwitch>().Select(o=>Value(o,o.isOn)).ToArray(),carts=All<Rigidbody>().Where(o=>o.CompareTag("ToolCart")).Select(o=>Value(o,true)).ToArray(),
                doors=All<ExitDoor>().Select(o=>Value(o,o.IsOpening)).ToArray(),robots=All<PatrolRobot>().Select(o=>o.Capture()).ToArray()
            };
        }
        public bool SaveMission(string path=null){
            if(State!=Phase.Playing||Modal!="Pause"){SaveMessage="Pause the mission before saving.";return false;}
            if(RobotThreat){SaveMessage="Cannot save during detection, pursuit or search. Escape the scanner first.";return false;}
            try{bool ok=SaveStore.Write(CaptureSave(),path??SaveStore.FilePath,out string error);SaveMessage=ok?"MISSION SAVED":error;return ok;}
            catch(Exception e){SaveMessage="Save failed: "+e.Message;return false;}
        }
        public bool ContinueMission(string path=null){
            if(State!=Phase.Menu)return false;
            if(!SaveStore.Read(path??SaveStore.FilePath,SceneManager.GetActiveScene().path,out var data,out string error)){SaveMessage=error;return false;}
            // Validate object identities before mutating any gameplay state.
            try{CheckObjects<PickupItem>(data.pickups);CheckObjects<DrawerController>(data.drawers);CheckObjects<LampSwitch>(data.lamps);CheckObjects<ExitDoor>(data.doors);
                if(!All<PatrolRobot>().Select(o=>SaveStore.Key(o.transform)).OrderBy(k=>k).SequenceEqual(data.robots.Select(o=>o.key).OrderBy(k=>k)))throw new Exception("Robot layout changed.");
                var carts=All<Rigidbody>().Where(o=>o.CompareTag("ToolCart")).Select(o=>SaveStore.Key(o.transform)).OrderBy(k=>k);
                if(!carts.SequenceEqual(data.carts.Select(o=>o.key).OrderBy(k=>k)))throw new Exception("Cart layout changed.");
            }catch(Exception e){SaveMessage="Cannot continue: "+e.Message;return false;}
            pendingSave=data;Restart();return true;
        }
        static void CheckObjects<T>(SavedObject[] objects) where T:Component {
            if(!All<T>().Select(o=>SaveStore.Key(o.transform)).OrderBy(k=>k).SequenceEqual(objects.Select(o=>o.key).OrderBy(k=>k)))throw new Exception("Scene layout changed: "+typeof(T).Name);
        }
        // Older saves may have been made on the new footprint of the containment pod.
        internal static Vector3 ResolvePodOverlap(Vector3 position,CapsuleCollider capsule){
            var pod=GameObject.Find("R07_World/Devices/ContainmentPod");
            if(!pod||!capsule||!pod.TryGetComponent<Collider>(out var shell))return position;
            var footprint=shell.bounds;
            footprint.Expand(new Vector3(0,capsule.height,0));
            if(footprint.SqrDistance(position+capsule.center)<capsule.radius*capsule.radius){
                var bounds=shell.bounds;
                return new Vector3(bounds.center.x,.03f,bounds.min.z-capsule.radius-.18f);
            }
            return position;
        }
        IEnumerator RestorePending(){
            yield return null; // Let all component Start methods cache their authored closed poses.
            var s=pendingSave;pendingSave=null;if(s==null)yield break;
            Remaining=s.remaining;Power=s.power;Authorized=s.authorized;FanOn=s.fan;Cooling=s.cooling;CardAccepted=s.card;Pressure=s.pressure;Bypass=s.bypass;Secret=s.secret;
            items.Clear();foreach(var id in s.items)items.Add(id);Array.Copy(s.circuit,Circuit.Masks,9);
            foreach(var o in All<PickupItem>())o.Restore(s.pickups.Single(v=>v.key==SaveStore.Key(o.transform)).active);
            foreach(var o in All<DrawerController>())o.Restore(s.drawers.Single(v=>v.key==SaveStore.Key(o.transform)).active);
            foreach(var o in All<LampSwitch>())o.Restore(s.lamps.Single(v=>v.key==SaveStore.Key(o.transform)).active);
            foreach(var o in All<ExitDoor>())o.Restore(s.doors.Single(v=>v.key==SaveStore.Key(o.transform)).active);
            foreach(var o in All<Rigidbody>().Where(o=>o.CompareTag("ToolCart"))){var v=s.carts.Single(a=>a.key==SaveStore.Key(o.transform));o.transform.SetPositionAndRotation(v.position,Quaternion.Euler(v.rotation));o.position=v.position;o.rotation=Quaternion.Euler(v.rotation);o.linearVelocity=Vector3.zero;o.angularVelocity=Vector3.zero;}
            foreach(var o in All<PressureSensor>())o.Restore(Pressure);
            foreach(var o in All<PowerGate>())o.Restore(Power);
            foreach(var o in All<PatrolRobot>())o.Restore(s.robots.Single(v=>v.key==SaveStore.Key(o.transform)));
            var player=All<PlayerController>().Single();
            player.RestorePose(ResolvePodOverlap(s.playerPosition,player.GetComponent<CapsuleCollider>()),s.playerRotation,s.pitch,s.flashlight);
            UpdateLighting();State=Phase.Playing;SetModal("Pause");SaveMessage="SAVE LOADED / RESUME WHEN READY";
        }
    }
}
