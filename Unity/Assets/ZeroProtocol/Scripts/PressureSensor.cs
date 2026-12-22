using UnityEngine;
namespace ZeroProtocol {
    // Real non-trigger collision; cart must have Rigidbody + Collider + ToolCart tag.
    [RequireComponent(typeof(Collider))]
    public sealed class PressureSensor:MonoBehaviour {
        public Light signal;
        bool latched;
        public void Restore(bool value){latched=value;if(signal)signal.color=value?Color.green:Color.red;}
        void OnCollisionEnter(Collision collision){
            if(latched||collision.rigidbody==null||!collision.rigidbody.CompareTag("ToolCart"))return;
            latched=true;if(signal)signal.color=Color.green;
            var g=GameSession.Instance;if(g){g.PressPlate();g.GetComponent<LabFeedback>()?.Latch(signal?signal.transform.position:collision.GetContact(0).point);}
        }
    }
}
