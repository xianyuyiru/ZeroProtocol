using UnityEngine;
namespace ZeroProtocol {
    public sealed class PowerGate:Interactable {
        public float travel=2.6f,speed=1.1f;
        public Light signal;
        Vector3 closed;bool announced;
        public void Restore(bool power){announced=power;transform.localPosition=closed+Vector3.up*(power?travel:0);if(signal)signal.color=power?Color.cyan:Color.red;}
        void Start(){closed=transform.localPosition;}
        public override string Prompt=>"Inspect archive security shutter";
        public override void Use(GameSession g){g.Notify(g.Power?"Archive wing unlocked. Inspect the incident recorder.":"ARCHIVE LOCKED: restore main power in the Energy room.");}
        void Update(){var g=GameSession.Instance;if(!g)return;
            transform.localPosition=Vector3.MoveTowards(transform.localPosition,closed+Vector3.up*(g.Power?travel:0),speed*Time.deltaTime);
            if(signal)signal.color=g.Power?Color.cyan:Color.red;
            if(g.Power&&!announced){announced=true;g.Notify("POWER RESTORED: archive shutter released in Observation.",1);}
        }
    }
}
