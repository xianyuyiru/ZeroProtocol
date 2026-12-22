using UnityEngine;
namespace ZeroProtocol {
    public abstract class Interactable:MonoBehaviour {
        public string prompt="Interact";
        public virtual string Prompt=>prompt;
        public abstract void Use(GameSession game);
    }
}
