using System;
using static ZeroProtocol.FacilityText;
using UnityEngine;
namespace ZeroProtocol {
    // Dependency-free IMGUI baseline. Replace with uGUI/UI Toolkit in polish pass.
    public sealed partial class GameHUD:MonoBehaviour {
        PatrolRobot robot; string code="";bool help;GUIStyle title,body,small,button;Texture2D white;
        Color teal=new Color(.36f,.90f,.83f),panel=new Color(.035f,.085f,.115f,.96f);
        void Init(){if(white)return;white=Texture2D.whiteTexture;title=new GUIStyle(GUI.skin.label){fontSize=30,fontStyle=FontStyle.Bold};title.normal.textColor=teal;body=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};body.normal.textColor=Color.white;small=new GUIStyle(body){fontSize=14};button=new GUIStyle(GUI.skin.button){fontSize=18,fontStyle=FontStyle.Bold};if(Face)title.font=body.font=small.font=button.font=Face;}
        void Fill(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,white);GUI.color=old;}
        void Label(float x,float y,float w,float h,string s,GUIStyle style=null){GUI.Label(new Rect(x,y,w,h),T(s),style??body);}
        bool Btn(float x,float y,float w,float h,string s){return GUI.Button(new Rect(x,y,w,h),T(s),button);}
        void Panel(float x,float y,float w,float h,string heading){Fill(new Rect(x,y,w,h),panel);Fill(new Rect(x,y,w,3),teal);Label(x+24,y+17,w-48,45,heading,title);}
        void OnGUI(){var g=GameSession.Instance;if(!g)return;Init();Matrix4x4 old=GUI.matrix;GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
            var intro=g.GetComponent<IntroSequence>();if(intro&&intro.IsPlaying){intro.Draw();GUI.matrix=old;return;}
            if(g.State==GameSession.Phase.Menu){Panel(70,74,650,590,"ZERO PROTOCOL // R-07");Label(95,175,600,110,"The lab is locked down. Restore the grid, repair the core and escape.\nFirst-person environmental puzzle game.");if(Btn(95,305,470,56,"START MISSION"))g.Begin();GUI.enabled=hasSave;if(Btn(95,371,470,52,"CONTINUE SAVED MISSION"))g.ContinueMission();GUI.enabled=true;if(Btn(95,437,470,52,"CONTROLS"))help=!help;if(Btn(95,503,470,52,"QUIT"))Application.Quit();if(!string.IsNullOrEmpty(g.SaveMessage))Label(95,630,600,30,g.SaveMessage,small);if(help)Label(95,567,590,60,"WASD move / Mouse look / Shift run / Space jump / E interact / F flashlight / Tab inventory / M map / Esc pause",small);}
            else if(g.State==GameSession.Phase.Ending){DrawEnding(g);Label(325,302,630,70,Face?"剩余时间  "+Clock(g.Remaining)+"      档案  "+(g.Secret?"已取得":"未取得")+"      旁路  "+(g.Bypass?"已启用":"未启用"):"Remaining: "+Clock(g.Remaining)+"\nArchive: "+(g.Secret?"FOUND":"NOT FOUND")+"    Bypass: "+(g.Bypass?"USED":"NOT USED"));if(Btn(325,380,300,60,"RESTART"))g.Restart();if(Btn(645,380,290,60,"QUIT"))Application.Quit();}
            else{
                Fill(new Rect(24,24,680,100),panel);Label(40,28,650,44,"R-07  //  "+Clock(g.Remaining),title);Label(40,78,650,40,g.Objective(),small);
                Fill(new Rect(955,24,300,94),panel);Label(972,36,278,80,Face?"供电   "+Status(g.Power)+"     授权   "+Status(g.Authorized)+"\n风扇   "+Status(g.FanOn)+"     冷却   "+Status(g.Cooling)+"\n门禁   "+Status(g.CardAccepted)+"     压力   "+Status(g.Pressure):"POWER: "+Status(g.Power)+"\nAUTH: "+Status(g.Authorized)+"  FAN: "+Status(g.FanOn)+"\nCOOLANT: "+Status(g.Cooling)+"\nCARD: "+Status(g.CardAccepted)+"  PRESSURE: "+Status(g.Pressure),small);
                if(g.Modal==""){LocationStrip();Fill(new Rect(634,359,12,2),teal);Fill(new Rect(639,354,2,12),teal);if(!string.IsNullOrEmpty(g.Focus)){Fill(new Rect(360,550,560,44),panel);Label(375,558,530,35,g.Focus);}Label(30,677,1200,28,"WASD MOVE / SPACE JUMP / E USE  /  F LIGHT  /  TAB INVENTORY  /  M MAP  /  ESC PAUSE",small);}
                else DrawModal(g);
                DrawSecurityFeed(g);
                if(!robot)robot=FindFirstObjectByType<PatrolRobot>();if(g.Modal=="" && robot && robot.State!=PatrolRobot.Mode.Dormant){Fill(new Rect(440,140,400,64),panel);Label(455,146,370,30,(Face?"巡逻机器人  /  ":"SECURITY / ")+T(robot.State.ToString().ToUpper()),small);Fill(new Rect(455,180,370*robot.Suspicion,5),robot.Threatened?Color.red:teal);}
                if(g.Modal!="Map"&&!string.IsNullOrEmpty(g.Notice)){Fill(new Rect(235,622,810,46),panel);Label(249,631,782,35,g.Notice);}
            }
            DisplayControls(g);GUI.matrix=old;
        }
        static string Status(bool b)=>b?"OK":"--";
        static string Clock(float seconds){int s=Mathf.CeilToInt(seconds);return (s/60).ToString("00")+":"+(s%60).ToString("00");}
        string InventoryText(GameSession g){
            var lines=new System.Collections.Generic.List<string>();
            foreach(var item in g.Items)lines.Add(T(item));
            return lines.Count==0?(Face?"背包为空":"Empty"):string.Join("\n",lines);
        }
        float endingStart=-1;
        void DrawEnding(GameSession g){
            if(endingStart<0)endingStart=Time.unscaledTime;
            float progress=Mathf.Clamp01((Time.unscaledTime-endingStart)/1.6f);
            Fill(new Rect(0,0,1280,720),new Color(.01f,.04f,.07f,.65f*progress));
            Panel(300,170,680,380,g.Ending);
            char grade=g.Ending[0];
            Fill(new Rect(300,170,680*progress,4),grade=='F'?Color.red:grade=='B'?new Color(1,.62f,.2f):teal);
            string line=grade=='S'?"03:17 的记录已传出。封锁命令的签发人，终于出现在调查名单上。":
                grade=='A'?"冷却系统已稳定。你走出了研究站，事故记录仍留在档案室。":
                grade=='B'?"你穿过应急通道。身后的警报仍在响，研究站没有恢复正常。":
                "最后一道门落下。广播里再次传来那句命令：清除所有记录。";
            if(Face)Label(325,235,630,64,line.Substring(0,Mathf.CeilToInt(progress*line.Length)));
        }
        void DrawModal(GameSession g){
            if(g.Modal=="Map"){DrawMap(g);return;}
            if(g.Modal=="Evidence"){Panel(230,120,820,480,"INCIDENT 07 / RECOVERED RECORD");Label(260,195,760,290,"03:12 - The containment alarm was issued BEFORE the experiment failed.\n\n03:14 - Staff evacuation requests were rejected by command.\n\n03:17 - ZERO PROTOCOL: erase records, seal witnesses inside.\n\nEvidence copied to inventory. Restore cooling and escape with the archive to expose the cover-up.\n\nReturn through Observation to Control; read both maintenance notes to authorize the terminal.");if(Btn(260,525,760,50,"KEEP EVIDENCE / RETURN"))g.SetModal("");return;}
            if(g.Modal=="Circuit"){Panel(310,128,660,478,"POWER GRID / CONNECT ALL NODES");Label(337,181,605,35,"Rotate tiles. Connect WEST input to EAST output with no open ends.",small);
                for(int i=0;i<9;i++){int x=493+(i%3)*96,y=225+(i/3)*96;Rect r=new Rect(x,y,88,88);if(GUI.Button(r,""))g.Circuit.Rotate(i);int m=g.Circuit.Masks[i];float cx=x+44,cy=y+44;Fill(new Rect(cx-5,cy-5,10,10),teal);if((m&1)!=0)Fill(new Rect(cx-4,y+2,8,42),teal);if((m&2)!=0)Fill(new Rect(cx,cy-4,42,8),teal);if((m&4)!=0)Fill(new Rect(cx-4,cy,8,42),teal);if((m&8)!=0)Fill(new Rect(x+2,cy-4,42,8),teal);}
                Label(365,251,120,45,"INPUT >",small);Label(795,445,150,45,"> OUTPUT",small);
                if(Btn(338,531,290,54,"VALIDATE")){if(g.Circuit.IsSolved())g.RestorePower();else g.Notify("Circuit incomplete or leaking.",-1);}if(Btn(647,531,290,54,"CLOSE"))g.SetModal("");}
            else if(g.Modal=="Terminal"){Panel(300,210,680,315,"ADMIN AUTHENTICATION");Label(327,270,626,65,"Two maintenance notes contain the first and last two digits. Enter all four digits.");GUI.SetNextControlName("Code");code=GUI.TextField(new Rect(327,345,626,48),code,4,new GUIStyle(GUI.skin.textField){fontSize=28});if(Btn(327,428,300,52,"SUBMIT"))g.SubmitCode(code);if(Btn(650,428,303,52,"CLOSE"))g.SetModal("");}
            else if(g.Modal=="Inventory"){Panel(315,180,650,360,"INVENTORY");Label(342,248,598,190,InventoryText(g));if(Btn(342,470,598,48,"CLOSE"))g.SetModal("");}
            else if(g.Modal=="Bypass"){Panel(300,220,680,300,"EMERGENCY BYPASS");Label(325,287,630,100,"Leave early for B, or complete all repairs before leaving for A or S.");if(Btn(325,418,300,58,"CONFIRM"))g.ConfirmBypass();if(Btn(650,418,300,58,"CANCEL"))g.SetModal("");}
            else if(g.Modal=="Pause"){Panel(390,90,500,560,"MISSION PAUSED");if(Btn(420,190,440,60,"RESUME"))g.SetModal("");if(Btn(420,270,440,60,"SAVE MISSION"))g.SaveMission();if(Btn(420,350,440,60,"RESET TOOL CART"))g.ResetCart();if(Btn(420,430,440,60,"RESTART"))g.Restart();if(Btn(420,510,440,48,"QUIT"))Application.Quit();Label(420,570,440,55,g.SaveMessage,small);}
        }
    }
}

