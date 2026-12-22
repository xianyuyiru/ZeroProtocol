using UnityEngine;
namespace ZeroProtocol {
    public sealed partial class GameHUD {
        PlayerController mapPlayer;
        public static string RoomAt(Vector3 p){
            if(p.z>=14&&p.x<0)return "ARCHIVE 07";
            if(p.z>=8&&p.x<0)return "OBSERVATION";
            if(p.z>1.4f)return p.x<0?"CONTROL":"CORE LAB";
            if(p.z< -1.4f)return p.x<0?"ENERGY":"SECURITY";
            return "MAIN CORRIDOR";
        }
        void LocationStrip(){
            if(!mapPlayer)mapPlayer=FindFirstObjectByType<PlayerController>();
            if(!mapPlayer)return;
            Fill(new Rect(24,128,375,32),panel);
            Label(38,133,350,26,FacilityText.T(RoomAt(mapPlayer.transform.position))+FacilityText.T("  /  [M] MAP"),small);
        }
        void MapRoom(float x,float y,float w,float h,string name,string contents){
            Fill(new Rect(x,y,w,h),new Color(.075f,.16f,.20f));
            Fill(new Rect(x,y,w,3),teal);
            Label(x+10,y+8,w-20,27,name,new GUIStyle(body){fontStyle=FontStyle.Bold});
            Label(x+10,y+38,w-20,h-40,contents,small);
        }
        void PlayerMarker(Transform player){
            var p=player.position;
            float x=p.x<0?Mathf.Lerp(135,415,(p.x+10)/10):Mathf.Lerp(435,715,p.x/10);
            float y=p.z>=14?Mathf.Lerp(217,135,(p.z-14)/6):
                p.z>=8?Mathf.Lerp(309,227,(p.z-8)/6):
                p.z>1.4f?Mathf.Lerp(419,319,(p.z-1.4f)/6.6f):
                p.z< -1.4f?Mathf.Lerp(482,582,(-1.4f-p.z)/6.6f):Mathf.Lerp(472,429,(p.z+1.4f)/2.8f);
            var saved=GUI.matrix;
            var pivot=new Vector3(x,y,0);
            GUI.matrix=saved*Matrix4x4.Translate(pivot)*Matrix4x4.Rotate(Quaternion.Euler(0,0,player.eulerAngles.y))*Matrix4x4.Translate(-pivot);
            for(int i=0;i<10;i++){
                Fill(new Rect(x-i-2,y-14+2*i,2*i+4,4),Color.black);
            }
            for(int i=0;i<10;i++){
                Fill(new Rect(x-i,y-12+2*i,2*i+1,2),new Color(1,.76f,.2f));
            }
            GUI.matrix=saved;
        }
        void DrawMap(GameSession g){
            Fill(new Rect(0,0,1280,720),new Color(.015f,.025f,.035f,.95f));
            Panel(105,65,1070,590,"FACILITY MAP / NORTH UP");
            MapRoom(135,135,280,82,"ARCHIVE 07","Optional evidence / patrol robot");
            MapRoom(135,227,280,82,"OBSERVATION","Access from rear of Control");
            MapRoom(135,319,280,100,"01  CONTROL","Locker: FUSE / terminal / desk lamp");
            MapRoom(435,319,280,100,"03  CORE LAB","Fan / coolant / KEYCARD on table");
            Fill(new Rect(135,429,580,43),new Color(.10f,.29f,.30f));
            Label(150,437,550,30,"MAIN CORRIDOR                         EXIT >",small);
            MapRoom(135,482,280,100,"02  ENERGY","Power cabinet / maintenance note B");
            MapRoom(435,482,280,100,"04  SECURITY","Card reader / cart / pressure bumper");
            Label(750,139,390,47,"CURRENT LOCATION",title);
            if(!mapPlayer)mapPlayer=FindFirstObjectByType<PlayerController>();
            if(mapPlayer)PlayerMarker(mapPlayer.transform);
            Label(750,188,390,45,mapPlayer?RoomAt(mapPlayer.transform.position):"Unknown");
            Label(750,239,390,47,"NEXT OBJECTIVE",title);
            Label(750,288,390,90,g.Objective());
            Label(750,389,390,155,"SECURITY: opposite Core Lab. Walk into the cart to push it against the marked bumper.\n\nRobot patrols Observation / Archive after power is restored. Avoid its scanner.",small);
            Label(135,598,570,30,"M / Esc closes map. Mission timer continues.",small);
            if(Btn(750,575,390,50,"RETURN TO MISSION"))g.SetModal("");
        }
    }
}
