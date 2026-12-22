using UnityEngine;
namespace ZeroProtocol {
    public sealed class ArchiveTerminal:Interactable {
        public Light warning;
        public AudioSource alarm;
        float warningTime;
        public override string Prompt=>"Read incident recorder / recover evidence";
        public override void Use(GameSession g){
            if(!g.CanMove)return;
            if(!g.Power){g.Notify("Recorder offline. Restore facility power.",-1);return;}
            if(!g.Has("ARCHIVE")){g.Pick("ARCHIVE");warningTime=6;if(alarm)alarm.Play();}
            g.SetModal("Evidence");
        }
        void Update(){if(warningTime>0){warningTime-=Time.deltaTime;if(warning)warning.enabled=((int)(warningTime*2)%2)==0;}else if(warning)warning.enabled=false;}
    }
}
