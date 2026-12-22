using UnityEngine;
namespace ZeroProtocol {
    public sealed class ExitDoor:Interactable {
        public Transform panel;
        public float travel=2.8f,speed=1.6f;
        Vector3 closed;bool opening;
        public bool IsOpening=>opening;
        public void Restore(bool value){opening=value;if(panel)panel.localPosition=closed+(opening?Vector3.up*travel:Vector3.zero);}
        void Start(){if(!panel)panel=transform;closed=panel.localPosition;}
        public override string Prompt=>opening?"Exit facility":"Unlock exit";
        public override void Use(GameSession g){Request(g);}
        public void Request(GameSession g){if(!g.Ready&&!g.Bypass){g.TryEscape();return;}opening=true;g.Notify("Door opening. Use exit terminal to evacuate.",1);}
        void Update(){if(opening&&panel)panel.localPosition=Vector3.MoveTowards(panel.localPosition,closed+Vector3.up*travel,speed*Time.deltaTime);}
        public bool Opened=>opening&&Vector3.Distance(panel.localPosition,closed+Vector3.up*travel)<.05f;
    }
}
