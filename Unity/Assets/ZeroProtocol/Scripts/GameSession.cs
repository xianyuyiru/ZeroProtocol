using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace ZeroProtocol {
    public sealed partial class GameSession:MonoBehaviour {
        public static GameSession Instance { get; private set; }
        public enum Phase { Menu, Playing, Ending }
        public Phase State {get;private set;}=Phase.Menu;
        public string Modal {get;private set;}="";
        public float duration=900f;
        public float Remaining {get;private set;}
        public bool Power {get;private set;}
        public bool Authorized {get;private set;}
        public bool FanOn {get;private set;}
        public bool Cooling {get;private set;}
        public bool CardAccepted {get;private set;}
        public bool Pressure {get;private set;}
        public bool Bypass {get;private set;}
        public bool Secret {get;private set;}
        public bool Ready => Power&&Authorized&&FanOn&&Cooling&&CardAccepted&&Pressure;
        public bool CanMove => State==Phase.Playing&&Modal=="";
        public string Ending {get;private set;}="";
        public string Notice {get;private set;}="";
        public string Focus {get;set;}="";
        public Light[] mainLights;
        public Light[] emergencyLights;
        public AudioSource audioSource;
        public AudioClip click,success,error;
        public CircuitPuzzle Circuit {get;private set;}=new CircuitPuzzle();
        readonly HashSet<string> items=new HashSet<string>();
        float noticeUntil;
        public IEnumerable<string> Items=>items;
        void Awake(){Instance=this;gameObject.AddComponent<LabFeedback>();Remaining=duration;foreach(var rb in All<Rigidbody>())if(rb.CompareTag("ToolCart")&&!rb.GetComponent<CartRecovery>())rb.gameObject.AddComponent<CartRecovery>();}
        public void ResetCart(){foreach(var cart in All<CartRecovery>())cart.TryReset(this);}
        public bool RobotThreat {get{foreach(var robot in All<PatrolRobot>())if(robot.Threatened)return true;return false;}}
        public void ApplyRobotShock(){Remaining=Mathf.Max(0,Remaining-20);Notify("SECURITY SHOCK: -20 seconds. Unit rebooting; get clear!",-1);if(Remaining<=0)Finish("F / PERMANENT LOCKDOWN");}
        void Start(){UpdateLighting();SyncCursor();if(pendingSave!=null)StartCoroutine(RestorePending());}
        void OnDestroy(){if(Instance==this)Instance=null;Time.timeScale=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        void Update(){
            if(State==Phase.Playing&&Input.GetKeyDown(KeyCode.M)&&(Modal==""||Modal=="Map"))SetModal(Modal==""?"Map":"");
            if(State==Phase.Playing&&Input.GetKeyDown(KeyCode.Escape)){SetModal(Modal==""?"Pause":"");}
            if(State==Phase.Playing&&Input.GetKeyDown(KeyCode.Tab)&&(Modal==""||Modal=="Inventory"))SetModal(Modal==""?"Inventory":"");
            if(State==Phase.Playing&&Modal!="Pause"){Remaining=Mathf.Max(0,Remaining-Time.unscaledDeltaTime);if(Remaining<=0)Finish("F / PERMANENT LOCKDOWN");}
            if(Time.unscaledTime>noticeUntil)Notice="";
        }
        public void Begin(){if(State!=Phase.Menu)return;var intro=GetComponent<IntroSequence>();if(intro)intro.Play(this);else StartMission();}
        public void StartMission(){if(State!=Phase.Menu)return;State=Phase.Playing;SetModal("");Notify("Find the spare fuse in the control room locker.",0);}
        public void SetModal(string s){Modal=s;Time.timeScale=(s=="Pause"||State==Phase.Ending)?0f:1f;SyncCursor();}
        void SyncCursor(){bool locked=CanMove;Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked;}
        public void Notify(string msg,int sound=0){Notice=msg;noticeUntil=Time.unscaledTime+4.5f;AudioClip c=sound>0?success:sound<0?error:click;if(audioSource&&c)audioSource.PlayOneShot(c);}
        public bool Has(string item){return items.Contains(item);}
        public void Pick(string item){items.Add(item);if(item=="ARCHIVE")Secret=true;Notify("Acquired: "+item,1);}
        public void OpenPower(){if(Power){Notify("Power grid online.");return;}if(!Has("FUSE")){Notify("Missing FUSE. Check the control room locker.",-1);return;}SetModal("Circuit");}
        public void RestorePower(){if(Power||!Has("FUSE")||!Circuit.IsSolved())return;items.Remove("FUSE");Power=true;UpdateLighting();GetComponent<LabFeedback>()?.DevicePulse(DeviceAction.ActionType.Power);var hud=GetComponent<GameHUD>();if(hud)hud.StartSecurityFeed();SetModal("");Notify("Power restored. Access the control terminal.",1);}
        void UpdateLighting(){if(mainLights!=null)foreach(var l in mainLights)if(l)l.enabled=Power;if(emergencyLights!=null)foreach(var l in emergencyLights)if(l)l.enabled=!Power;}
        public void OpenTerminal(){if(!Power){Notify("No main power.",-1);return;}if(Authorized){Notify("Administrator authorized.");return;}SetModal("Terminal");}
        // Fictional in-game code, assembled from visible environmental clues.
        public void SubmitCode(string value){if(!Power||Authorized)return;if(value.Trim()!="7319"){Notify("Access denied. Read the two maintenance notes.",-1);return;}Authorized=true;SetModal("");Notify("Authorized. Repair cooling in Core Lab.",1);}
        public bool ToggleFan(){if(!Power||!Authorized){Notify("Fan locked: restore power and terminal authorization.",-1);return false;}FanOn=!FanOn;if(!FanOn)Cooling=false;Notify(FanOn?"Fan running.":"Fan stopped. Coolant disabled.",1);return true;}
        public bool ToggleCooling(){if(!FanOn){Notify("Start the ventilation fan first.",-1);return false;}Cooling=!Cooling;Notify(Cooling?"Coolant flow stabilized.":"Coolant stopped.",1);return true;}
        public void ReadCard(){if(!Authorized||!Has("KEYCARD")){Notify("Requires terminal authorization and KEYCARD.",-1);return;}CardAccepted=true;GetComponent<LabFeedback>()?.DevicePulse(DeviceAction.ActionType.Card);Notify("Credential accepted. Move cart onto pressure sensor.",1);}
        public void PressPlate(){if(Pressure)return;Pressure=true;Notify("Pressure interlock latched.",1);}
        public void RequestBypass(){if(!Power||!Authorized||!CardAccepted){Notify("Bypass requires power, authorization and card.",-1);return;}SetModal("Bypass");}
        public void ConfirmBypass(){if(Power&&Authorized&&CardAccepted){Bypass=true;SetModal("");Notify("Bypass active. Exit now for B or finish all repairs for A or S.",1);}}
        public void TryEscape(){if(State!=Phase.Playing)return;if(Ready)Finish(Secret?"S / ZERO PROTOCOL":"A / SUCCESSFUL ESCAPE");else if(Bypass)Finish("B / EMERGENCY EVACUATION");else Notify("Exit interlocked. Complete cooling, card and pressure sensor.",-1);}
        void Finish(string result){Ending=result;State=Phase.Ending;SetModal("");}
        public void Restart(){Time.timeScale=1;SceneManager.LoadScene(SceneManager.GetActiveScene().path);}
        public string Objective(){
            if(!Power)return Has("FUSE")?"02 / ENERGY ROOM: repair the power grid":"01 / CONTROL: open locker and find fuse";
            if(!Authorized)return "03 / CONTROL: read notes and unlock terminal";
            if(Bypass&&!Ready)return "07 / CORRIDOR EAST: bypass active / evacuate now or finish repairs";
            if(!FanOn||!Cooling)return "04 / CORE LAB: run fan and cooling unit";
            if(!CardAccepted&&Has("KEYCARD"))return "05 / SECURITY: use the reader opposite Core Lab";
            if(!CardAccepted)return "05 / CORE LAB: collect card; validate in Security";
            if(!Pressure)return "06 / SECURITY: push tool cart to pressure bumper";
            return "07 / CORRIDOR EAST: unlock exit and escape";
        }
    }
}
