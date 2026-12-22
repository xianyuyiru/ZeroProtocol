using UnityEngine;
namespace ZeroProtocol {
    public sealed class PickupItem:Interactable {
        public bool Collected {get;private set;}
        public string itemId="FUSE";
        public void Restore(bool collected){Collected=collected;gameObject.SetActive(!collected);}
        public override void Use(GameSession game){if(!game.CanMove||Collected)return;Collected=true;game.Pick(itemId);gameObject.SetActive(false);}
    }
}
