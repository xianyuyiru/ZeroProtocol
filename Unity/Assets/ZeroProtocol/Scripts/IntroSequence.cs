using UnityEngine;
namespace ZeroProtocol {
    // Independent opening prototype. No mission state or time is advanced during the shot.
    public sealed class IntroSequence:MonoBehaviour {
        public Camera view;
        public float duration=12f;
        public bool IsPlaying {get;private set;}
        Vector3 restPosition;Quaternion restRotation;float elapsed;GameSession session;
        public void Play(GameSession game){
            if(IsPlaying)return;
            if(!view){game.StartMission();return;}
            session=game;restPosition=view.transform.localPosition;restRotation=view.transform.localRotation;
            elapsed=0;IsPlaying=true;
            view.transform.localPosition=restPosition+new Vector3(0,-.65f,0);
            view.transform.localRotation=Quaternion.Euler(18,0,-12);
        }
        void Update(){
            if(!IsPlaying)return;
            elapsed+=Time.unscaledDeltaTime;
            float t=Mathf.Clamp01(elapsed/Mathf.Max(1,duration));
            float ease=t*t*(3-2*t);
            view.transform.localPosition=restPosition+Vector3.down*(.65f*(1-ease));
            view.transform.localRotation=Quaternion.Euler(18*(1-ease),0,-12*(1-ease));
            if(elapsed>=duration||(elapsed>.4f&&Input.GetKeyDown(KeyCode.Space)))Finish();
        }
        void Finish(){view.transform.localPosition=restPosition;view.transform.localRotation=restRotation;IsPlaying=false;session.StartMission();}
        public void Draw(){
            GUI.DrawTexture(new Rect(0,0,1280,92),Texture2D.blackTexture);
            GUI.DrawTexture(new Rect(0,570,1280,150),Texture2D.blackTexture);
            var style=new GUIStyle(GUI.skin.label){fontSize=23,alignment=TextAnchor.MiddleCenter,wordWrap=true};style.normal.textColor=Color.white;
            if(FacilityText.Face)style.font=FacilityText.Face;
            string text=elapsed<4?"R-07 RESEARCH FACILITY / 03:17 AM":elapsed<8?"SYSTEM: Containment failure. All exits are sealed.":"UNKNOWN SIGNAL: Restore the power. Do not trust the evacuation order.";
            GUI.Label(new Rect(110,590,1060,64),FacilityText.T(text),style);
            style.fontSize=15;GUI.Label(new Rect(440,665,400,30),FacilityText.T("SPACE / SKIP INTRO"),style);
        }
    }
}
