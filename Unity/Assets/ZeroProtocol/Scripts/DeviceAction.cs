using UnityEngine;
namespace ZeroProtocol {
    public sealed class DeviceAction:Interactable {
        public enum ActionType { Power,Terminal,Card,Note,Bypass,Exit,Info }
        public ActionType action;
        [TextArea]public string text;
        public ExitDoor door;
        public override void Use(GameSession g){
            if(!g.CanMove)return;
            switch(action){
                case ActionType.Power:g.OpenPower();break;
                case ActionType.Terminal:g.OpenTerminal();break;
                case ActionType.Card:g.ReadCard();break;
                case ActionType.Note:case ActionType.Info:g.Notify(text);break;
                case ActionType.Bypass:g.RequestBypass();break;
                case ActionType.Exit:if(door)door.Request(g);else g.TryEscape();break;
            }
        }
    }
}
