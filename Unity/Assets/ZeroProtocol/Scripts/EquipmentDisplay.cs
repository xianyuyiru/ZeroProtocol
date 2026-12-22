using UnityEngine;
namespace ZeroProtocol {
 public sealed class EquipmentDisplay:MonoBehaviour {
  public enum SystemId { Grid,Reader,Cooling,Pressure,Exit }
  public SystemId systemId;
  public TextMesh caption;
  string previous;
  void Update(){
   var g=GameSession.Instance;
   if(!g||!caption)return;
   bool ok;string line;
   switch(systemId){
    case SystemId.Grid:ok=g.Power;line=ok?"GRID  /  ONLINE":"GRID  /  FUSE";break;
    case SystemId.Reader:ok=g.CardAccepted;line=ok?"ACCESS  OK":"SCAN  CARD";break;
    case SystemId.Cooling:ok=g.Cooling;line=ok?"FLOW  /  ON":g.FanOn?"FLOW  /  READY":"FAN  REQUIRED";break;
    case SystemId.Pressure:ok=g.Pressure;line=ok?"LATCHED":"PUSH  >";break;
    default:ok=g.Ready||g.Bypass;line=ok?"EXIT  /  READY":"EXIT  /  LOCK";break;
   }
   if(previous==line)return;
   previous=line;caption.text=line;
   caption.color=ok?new Color(.22f,1,.74f):new Color(1,.72f,.26f);
  }
 }
}