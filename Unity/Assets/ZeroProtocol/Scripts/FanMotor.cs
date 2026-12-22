using UnityEngine;
namespace ZeroProtocol {
    // B: continuous local-axis rotation; stop/resume with E.
    public sealed class FanMotor:Interactable {
        public Transform rotor;
        public Vector3 localAxis=Vector3.forward;
        public float degreesPerSecond=540f;
        public override void Use(GameSession g){if(g.ToggleFan() && g.FanOn)g.GetComponent<LabFeedback>()?.AirPulse(this,false);}
        void Update(){var g=GameSession.Instance;if(g&&g.State==GameSession.Phase.Playing&&g.Modal!="Pause"&&g.FanOn&&rotor)rotor.Rotate(localAxis,degreesPerSecond*Time.deltaTime,Space.Self);}
    }
}
