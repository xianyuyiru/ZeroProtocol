using UnityEngine;
namespace ZeroProtocol {
    public sealed class EscapeZone:MonoBehaviour {
        public ExitDoor door;
        void OnTriggerStay(Collider other){var g=GameSession.Instance;if(g&&door&&door.Opened&&other.GetComponentInParent<PlayerController>())g.TryEscape();}
    }
}
