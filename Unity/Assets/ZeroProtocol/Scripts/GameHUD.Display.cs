using UnityEngine;
using System;
using static ZeroProtocol.FacilityText;

namespace ZeroProtocol {
    public sealed partial class GameHUD {
        static bool fastGraphics, showRate;
        bool hasSave;
        float nextDiskCheck, nextRate, nextChange, showUntil;
        int frameTotal;
        float lastRateTime;
        string rateText="", resolutionText="";
        int desktopWidth, desktopHeight;
        static bool profileActive;

        void Awake(){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            var display=Screen.currentResolution;
            desktopWidth=display.width;desktopHeight=display.height;
            if(profileActive)return;
            profileActive=true;
            var args=Environment.GetCommandLineArgs();
            bool explicitSize=Array.Exists(args, x=>x=="-screen-fullscreen"||x=="-screen-width"||x=="-screen-height"||x=="-recordRoute");
            QualitySettings.maxQueuedFrames=1;
            if(!explicitSize)SetMode(true);
#endif
        }

        void SetMode(bool fullscreen){
            if(Application.isEditor||Time.realtimeSinceStartup<nextChange)return;
            nextChange=Time.realtimeSinceStartup+.35f;
            int w=fullscreen?desktopWidth:Mathf.Min(1600,desktopWidth*3/4);
            int h=fullscreen?desktopHeight:Mathf.Min(900,desktopHeight*3/4);
            if(fullscreen&&fastGraphics){
                float factor=Mathf.Clamp(1440f/desktopWidth,.67f,.8f);
                if(desktopWidth>1280)factor=Mathf.Max(factor,1280f/desktopWidth);
                else factor=1;
                w=2*Mathf.RoundToInt(desktopWidth*factor/2);
                h=2*Mathf.RoundToInt(desktopHeight*factor/2);
            }
            var mode=fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
            if(Screen.fullScreenMode!=mode||Screen.width!=w||Screen.height!=h)
                Screen.SetResolution(w,h,mode);
        }
        public void ToggleScreen(){
            SetMode(!Screen.fullScreen);
            showUntil=Time.unscaledTime+2;
        }
        public void ToggleGraphics(){
            if(Time.realtimeSinceStartup<nextChange)return;
            fastGraphics=!fastGraphics;
            QualitySettings.antiAliasing=fastGraphics?0:2;
            QualitySettings.shadowDistance=fastGraphics?16:150;
            QualitySettings.pixelLightCount=fastGraphics?2:4;
            if(Screen.fullScreen)SetMode(true);
            showUntil=Time.unscaledTime+2;
        }
        void Update(){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(Input.GetKeyDown(KeyCode.F11))ToggleScreen();
            if(Input.GetKeyDown(KeyCode.F10))ToggleGraphics();
            if(Input.GetKeyDown(KeyCode.F9))showRate=!showRate;
#endif
            float now=Time.unscaledTime;
            if(GameSession.Instance && GameSession.Instance.State==GameSession.Phase.Menu && now>=nextDiskCheck){
                nextDiskCheck=now+.8f;hasSave=SaveStore.Exists;
            }
            frameTotal++;
            if(now>=nextRate){
                if(now>lastRateTime)rateText=Mathf.RoundToInt(frameTotal/(now-lastRateTime))+" FPS";
                resolutionText=Screen.width+" × "+Screen.height;
                frameTotal=0;lastRateTime=now;nextRate=now+.5f;
            }
        }
        void DisplayControls(GameSession g){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(g.State==GameSession.Phase.Menu||g.Modal=="Pause"){
                float x=g.State==GameSession.Phase.Menu?848:926;
                Panel(x,386,296,248,Face?"显示设置":"DISPLAY");
                Label(x+22,447,258,25,resolutionText+"   /   "+rateText,small);
                if(Btn(x+20,482,256,52,Screen.fullScreen?(Face?"F11   切换窗口":"F11   WINDOWED"):(Face?"F11   切换全屏":"F11   FULLSCREEN")))ToggleScreen();
                if(Btn(x+20,546,256,52,fastGraphics?(Face?"F10   当前：流畅":"F10   PERFORMANCE"):(Face?"F10   当前：画质":"F10   QUALITY")))ToggleGraphics();
            }else if(showRate||Time.unscaledTime<showUntil){
                Fill(new Rect(927,642,323,36),panel);
                Label(937,646,307,30,rateText+"   "+resolutionText+"   "+(fastGraphics?"ECO":"HQ"),small);
            }
#endif
        }
    }
}