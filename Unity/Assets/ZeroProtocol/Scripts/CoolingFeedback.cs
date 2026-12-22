using UnityEngine;
namespace ZeroProtocol {
    // C: particle feedback follows actual device state, not only a one-shot animation.
    public sealed class CoolingFeedback:Interactable {
        public ParticleSystem steam;
        public Light status;
        bool last;
        void Start(){if(!steam)steam=GetComponentInChildren<ParticleSystem>();Apply(false);}
        void Apply(bool on){if(steam){if(on)steam.Play();else steam.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);}if(status){status.enabled=true;status.color=on?Color.cyan:new Color(1,.23f,.07f);}}
        public override void Use(GameSession g){if(g.ToggleCooling() && g.Cooling)g.GetComponent<LabFeedback>()?.AirPulse(this,true);}
        void Update(){var g=GameSession.Instance;if(g&&g.Cooling!=last){last=g.Cooling;Apply(last);}}
    }
}
