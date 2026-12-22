using UnityEngine;
namespace ZeroProtocol {
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CartRecovery:MonoBehaviour {
        Rigidbody body;Vector3 home,center,extents;Quaternion rotation;
        public Vector3 Home=>home;
        void Awake(){
            body=GetComponent<Rigidbody>();home=transform.position;rotation=transform.rotation;
            var bounds=new Bounds(home,Vector3.zero);bool first=true;
            foreach(var c in GetComponentsInChildren<Collider>()){if(c.isTrigger)continue;if(first){bounds=c.bounds;first=false;}else bounds.Encapsulate(c.bounds);}
            center=bounds.center-home;extents=bounds.extents;
        }
        public bool TryReset(GameSession game){
            if(!game||game.State!=GameSession.Phase.Playing||game.Modal!="Pause")return false;
            // Keep a small floor clearance; refuse to materialize inside any solid actor or prop.
            Physics.SyncTransforms();
            foreach(var c in Physics.OverlapBox(home+center,Vector3.Max(extents-Vector3.one*.025f,Vector3.one*.01f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){
                if(c.attachedRigidbody==body)continue;
                game.Notify("Cart bay occupied. Move away from its starting position.",-1);return false;
            }
            transform.SetPositionAndRotation(home,rotation);body.position=home;body.rotation=rotation;
            body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero;
            game.Notify("Tool cart returned to its bay. Push it into the pressure bumper.",1);return true;
        }
    }
}
