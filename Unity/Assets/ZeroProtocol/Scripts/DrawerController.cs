using UnityEngine;
namespace ZeroProtocol {
    public sealed class DrawerController:Interactable {
        public Transform drawer;
        public GameObject contents;
        public Vector3 localTravel=new Vector3(0,0,-.45f);
        public float speed=1f;
        Vector3 closed;bool open;
        public bool IsOpen=>open;
        public void Restore(bool value){open=value;if(drawer)drawer.localPosition=closed+(open?localTravel:Vector3.zero);if(contents){var item=contents.GetComponent<PickupItem>();contents.SetActive(open&&(!item||!item.Collected));}}
        void Start(){if(drawer)closed=drawer.localPosition;if(contents)contents.SetActive(false);}
        public override string Prompt=>open?"Close drawer":"Open drawer";
        public override void Use(GameSession g){open=!open;g.GetComponent<LabFeedback>()?.Slide();if(contents){var item=contents.GetComponent<PickupItem>();contents.SetActive(open&&(!item||!item.Collected));}g.Notify(open?(contents&&contents.activeSelf?"Drawer open. Inspect the exposed fuse.":"Drawer empty."):"Drawer closed.");}
        void Update(){if(drawer){Vector3 target=closed+(open?localTravel:Vector3.zero);if(drawer.parent)target=drawer.parent.TransformPoint(target);drawer.position=Vector3.MoveTowards(drawer.position,target,speed*Time.deltaTime);}}
    }
}
