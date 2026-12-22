using System;
using System.Collections.Generic;
using UnityEngine;
namespace ZeroProtocol {
    [Serializable] public sealed class RobotSave {
        public string key;public Vector3 position,rotation,lastSeen;public int state,waypoint;
        public float suspicion,stateTime,lostTime,startup;
    }
    public sealed class PatrolRobot:MonoBehaviour {
        public enum Mode { Dormant,Patrol,Alert,Chase,Search,Return,Cooldown }
        public Mode State {get;private set;}
        public float Suspicion {get;private set;}
        public float patrolSpeed=1.15f,chaseSpeed=2.15f,sightRange=7f,warningSeconds=1.6f,searchSeconds=6f;
        public Light eyeLight;public AudioSource speaker;public AudioClip warningSound;
        public Vector3[] route={new Vector3(-5,0,16),new Vector3(-2,0,16),new Vector3(-3,0,17),new Vector3(-7,0,17),new Vector3(-5,0,13),new Vector3(-5,0,10)};
        PlayerController player;int waypoint;float stateTime,lostTime,startup,repath;Vector3 lastSeen;
        readonly PatrolNavigation navigation=new PatrolNavigation();List<Vector3> path=new List<Vector3>();int pathIndex;
        public bool Threatened=>State==Mode.Alert||State==Mode.Chase||State==Mode.Search;
        public bool CanSeePlayer(){
            if(!player)player=FindFirstObjectByType<PlayerController>();if(!player||!PatrolNavigation.InZone(player.transform.position))return false;
            Vector3 eye=eyeLight?eyeLight.transform.position:transform.position+Vector3.up*1.22f,target=player.transform.position+Vector3.up*1.1f,delta=target-eye;
            if(delta.magnitude>sightRange)return false;
            Vector3 flat=new Vector3(delta.x,0,delta.z);
            if(State!=Mode.Chase&&Vector3.Angle(transform.forward,flat)>55)return false;
            return Physics.Raycast(eye,delta.normalized,out var hit,delta.magnitude+.1f,~0,QueryTriggerInteraction.Ignore)&&hit.collider.GetComponentInParent<PlayerController>()==player;
        }
        void SetState(Mode value){State=value;stateTime=lostTime=0;repath=0;path.Clear();}
        void Update(){
            var g=GameSession.Instance;if(!g||g.State!=GameSession.Phase.Playing||g.Modal!="")return;
            if(!g.Power){State=Mode.Dormant;startup=0;UpdateEye();return;}
            float dt=Time.deltaTime;stateTime+=dt;startup+=dt;
            if(State==Mode.Dormant){if(startup>=4){SetState(Mode.Patrol);g.Notify("SECURITY UNIT ACTIVE: avoid its amber scanner in Observation.",-1);}UpdateEye();return;}
            if(State==Mode.Cooldown){if(stateTime>12)SetState(Mode.Return);UpdateEye();return;}
            bool visible=CanSeePlayer();
            if(visible){lastSeen=player.transform.position;lastSeen.y=0;lostTime=0;
                if(State==Mode.Patrol||State==Mode.Return){SetState(Mode.Alert);g.Notify("SCANNER DETECTING YOU: break line of sight!",-1);if(speaker&&warningSound)speaker.PlayOneShot(warningSound);}
                if(State==Mode.Search)SetState(Mode.Chase);
            }else lostTime+=dt;
            if(State==Mode.Alert){
                Suspicion=Mathf.Clamp01(Suspicion+(visible?dt/warningSeconds:-dt));
                if(visible)Face(lastSeen,dt);
                if(Suspicion>=1)SetState(Mode.Chase);else if(Suspicion<=0&&!visible)SetState(Mode.Return);
            }else if(State==Mode.Chase){
                Move(lastSeen,chaseSpeed,dt);
                if(visible&&Vector3.Distance(transform.position,lastSeen)<.85f){g.ApplyRobotShock();Suspicion=0;SetState(Mode.Cooldown);}
                else if(lostTime>2)SetState(Mode.Search);
            }else if(State==Mode.Search){
                if(Vector3.Distance(transform.position,lastSeen)>.7f)Move(lastSeen,patrolSpeed,dt);else transform.Rotate(0,65*dt,0);
                if(stateTime>=searchSeconds){Suspicion=0;SetState(Mode.Return);}
            }else if(State==Mode.Patrol||State==Mode.Return){
                Suspicion=0;if(route.Length>0){Move(route[waypoint%route.Length],patrolSpeed,dt);
                    if(Vector3.Distance(transform.position,route[waypoint%route.Length])<.45f){waypoint=(waypoint+1)%route.Length;SetState(Mode.Patrol);}}
            }
            UpdateEye();
        }
        void Move(Vector3 target,float speed,float dt){
            repath-=dt;if(repath<=0){path=navigation.Route(transform.position,target);pathIndex=0;repath=.85f;}
            while(pathIndex<path.Count&&Vector3.Distance(transform.position,path[pathIndex])<.10f)pathIndex++;
            if(pathIndex>=path.Count)return;
            Vector3 next=Vector3.MoveTowards(transform.position,path[pathIndex],speed*dt);
            if(!PatrolNavigation.Clear(next)){repath=0;return;}
            Face(path[pathIndex],dt);transform.position=next;
        }
        void Face(Vector3 target,float dt){Vector3 delta=target-transform.position;delta.y=0;if(delta.sqrMagnitude>.001f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),180*dt);}
        void UpdateEye(){if(eyeLight){eyeLight.enabled=State!=Mode.Dormant;eyeLight.color=Threatened?Color.red:State==Mode.Cooldown?Color.cyan:new Color(1,.65f,.12f);}}
        public RobotSave Capture()=>new RobotSave{key=SaveStore.Key(transform),position=transform.position,rotation=transform.eulerAngles,lastSeen=lastSeen,state=(int)State,waypoint=waypoint,suspicion=Suspicion,stateTime=stateTime,lostTime=lostTime,startup=startup};
        public void Restore(RobotSave s){transform.SetPositionAndRotation(s.position,Quaternion.Euler(s.rotation));State=(Mode)s.state;waypoint=s.waypoint;Suspicion=s.suspicion;stateTime=s.stateTime;lostTime=s.lostTime;startup=s.startup;lastSeen=s.lastSeen;repath=0;path.Clear();UpdateEye();}
    }
}
