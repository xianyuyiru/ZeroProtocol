using UnityEngine;
namespace ZeroProtocol {
    [RequireComponent(typeof(Rigidbody),typeof(CapsuleCollider))]
    public sealed partial class PlayerController:MonoBehaviour {
        public Camera view;
        public Light flashlight;
        public float walkSpeed=3.3f,runSpeed=5.1f,sensitivity=2.2f,range=3f;
        public float jumpSpeed=3.5f;
        Rigidbody body;Vector2 move;float pitch;bool sprint,jumpRequested,jumpArmed;Interactable target;
        public float Pitch=>pitch;
        public void RestorePose(Vector3 position,Vector3 angles,float savedPitch,bool lightOn){
            body=GetComponent<Rigidbody>();transform.SetPositionAndRotation(position,Quaternion.Euler(angles));body.position=position;body.rotation=Quaternion.Euler(angles);body.linearVelocity=Vector3.zero;body.angularVelocity=Vector3.zero;
            pitch=savedPitch;view.transform.localRotation=Quaternion.Euler(pitch,0,0);if(flashlight)flashlight.enabled=lightOn;
            move=Vector2.zero;sprint=jumpRequested=jumpArmed=false;ResetFeet();
        }
        float beamIntensity;
        void Start(){if(flashlight)beamIntensity=flashlight.intensity;body=GetComponent<Rigidbody>();body.freezeRotation=true;PrepareFeet();}
        void Update(){var game=GameSession.Instance;if(!game||!game.CanMove){move=Vector2.zero;sprint=false;jumpRequested=false;jumpArmed=false;if(game)game.Focus="";return;}
            move=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));move=Vector2.ClampMagnitude(move,1);sprint=Input.GetKey(KeyCode.LeftShift);
            float turn=Input.GetAxis("Mouse X")*sensitivity;
            if(turn!=0)transform.Rotate(0,turn,0);
            pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*sensitivity,-82,82);view.transform.localRotation=Quaternion.Euler(pitch,0,0);
            if(Input.GetKeyDown(KeyCode.F)&&flashlight)flashlight.enabled=!flashlight.enabled;
            if(!Input.GetKey(KeyCode.Space))jumpArmed=true;
            if(jumpArmed&&Input.GetKeyDown(KeyCode.Space)){jumpRequested=true;jumpArmed=false;}
            target=null;RaycastHit hit;if(Physics.Raycast(view.transform.position,view.transform.forward,out hit,range,~0,QueryTriggerInteraction.Ignore))target=hit.collider.GetComponentInParent<Interactable>();
            if(flashlight&&flashlight.enabled){
                float distance=hit.collider?hit.distance:range;
                float exposure=Mathf.SmoothStep(.19f,1f,Mathf.InverseLerp(.55f,2.9f,distance));
                flashlight.intensity=Mathf.Lerp(flashlight.intensity,beamIntensity*exposure,1f-Mathf.Exp(-12f*Time.deltaTime));
            }
            game.Focus=target?"[E] "+target.Prompt:"";
            if(target&&Input.GetKeyDown(KeyCode.E))target.Use(game);
        }
        void FixedUpdate(){
            if(!body)return;
            Vector3 v=(transform.right*move.x+transform.forward*move.y)*(sprint?runSpeed:walkSpeed);
            float vertical=body.linearVelocity.y;
            RaycastHit ground;
            bool grounded=Physics.Raycast(transform.position+Vector3.up*.35f,Vector3.down,out ground,.43f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f;
            var game=GameSession.Instance;
            bool jumping=jumpRequested&&game&&game.CanMove&&grounded&&vertical<=.1f;
            TrackFeet(grounded,jumping,vertical,game&&game.CanMove);
            if(jumping)vertical=jumpSpeed;
            jumpRequested=false;
            body.linearVelocity=new Vector3(v.x,vertical,v.z);
        }
    }
}
