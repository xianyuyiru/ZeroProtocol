using UnityEngine;
namespace ZeroProtocol {
    // A: visible on/off state, explicitly uses bool and component control.
    public sealed class LampSwitch:Interactable {
        public Light lamp;
        public bool isOn=true;
        void Start(){if(!lamp)lamp=GetComponentInChildren<Light>();Apply();}
        void Apply(){if(lamp)lamp.enabled=isOn;}
        public void Restore(bool value){isOn=value;Apply();}
        public override string Prompt=>isOn?"Switch lamp OFF":"Switch lamp ON";
        public override void Use(GameSession g){isOn=!isOn;Apply();g.Notify(isOn?"Desk lamp ON":"Desk lamp OFF");}
    }
}
