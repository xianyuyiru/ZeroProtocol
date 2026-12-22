using UnityEngine;
namespace ZeroProtocol {
    public sealed class EscapeTerminal:Interactable {
        public ExitDoor exit;
        public override void Use(GameSession g){if(exit&&exit.Opened)g.TryEscape();else if(exit)exit.Request(g);else g.Notify("Door not configured.",-1);}
    }
}
