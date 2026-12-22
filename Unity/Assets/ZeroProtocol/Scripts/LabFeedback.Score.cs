using UnityEngine;
using System.Collections;
namespace ZeroProtocol {
    public sealed partial class LabFeedback {
        AudioSource score;
        Shader waveShader;
        Mesh plane;
        bool muted;
        PatrolRobot sentinel;
        void BeginScore(){
            sentinel=FindFirstObjectByType<PatrolRobot>();
            score=gameObject.AddComponent<AudioSource>();
            score.playOnAwake=false;score.spatialBlend=0;score.loop=true;
            score.priority=180;score.volume=0;
            score.clip=Resources.Load<AudioClip>("SignalDrift");
            if(score.clip)score.Play();
            waveShader=Resources.Load<Shader>("LabWave");
            plane=new Mesh{name="ResonancePlane"};
            plane.vertices=new[]{new Vector3(-1,-1),new Vector3(-1,1),new Vector3(1,1),new Vector3(1,-1)};
            plane.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
            plane.triangles=new[]{0,1,2,0,2,3};
        }
        void Mix(){
            if(Input.GetKeyDown(KeyCode.F8))muted=!muted;
            bool quiet=game.Modal=="Pause"||game.State==GameSession.Phase.Ending;
            bool cue=(game.audioSource&&game.audioSource.isPlaying)||(sentinel&&sentinel.Threatened);
            bool nearby=(fan&&fan.isPlaying&&player&&(player.position-fan.transform.position).sqrMagnitude<24)
                ||(cooling&&cooling.isPlaying&&player&&(player.position-cooling.transform.position).sqrMagnitude<24);
            float target=muted?0f:quiet ? .019f:cue ? .014f:nearby ? .031f:game.Power ? .059f:.052f;
            float speed=target<score.volume?50f:1.65f;
            score.volume=Mathf.Lerp(score.volume,target,1-Mathf.Exp(-speed*Time.unscaledDeltaTime));
        }
        public void DevicePulse(DeviceAction.ActionType type){
            foreach(var device in FindObjectsByType<DeviceAction>(FindObjectsSortMode.None)){
                if(device.action!=type)continue;
                var box=device.GetComponent<Collider>();
                if(!box)continue;
                bool power=type==DeviceAction.ActionType.Power;
                Vector3 pos=box.bounds.center;
                if(!power)pos.y+=box.bounds.extents.y*.51f;
                // Project onto the side facing the operator, even when approached at an angle.
                var cam=Camera.main;
                if(!cam)return;
                var direction=(cam.transform.position-pos).normalized;
                RaycastHit hit;
                if(box.Raycast(new Ray(cam.transform.position,-direction),out hit,5))pos=hit.point+direction*.06f;
                Color tint=power?new Color(.04f,.57f,1):new Color(.04f,1,.52f);
                Pulse(pos,Quaternion.LookRotation(direction),power ? .91f:.45f,tint);
                if(power)Pulse(new Vector3(player.position.x,.105f,player.position.z),Quaternion.Euler(90,0,0),4f,tint);
                break;
            }
        }
        public void AirPulse(Component device,bool cold){
            var box=device.GetComponent<Collider>();if(!box)return;
            var bounds=box.bounds;
            Vector3 pos=bounds.center+Vector3.back*(bounds.extents.z+.09f);
            if(cold)pos.y-=.33f;
            Pulse(pos,Quaternion.identity,cold ? .43f:.85f,cold?new Color(.08f,.95f,1):new Color(.12f,.54f,1));
        }
        void Pulse(Vector3 origin,Quaternion rotation,float radius,Color tint){
            if(waveShader&&plane)StartCoroutine(Wave(origin,rotation,radius,tint));
        }
        IEnumerator Wave(Vector3 origin,Quaternion rotation,float radius,Color tint){
            var obj=new GameObject("Resonance");
            obj.transform.SetPositionAndRotation(origin,rotation);
            obj.transform.localScale=Vector3.one*radius;
            obj.AddComponent<MeshFilter>().sharedMesh=plane;
            var mat=new Material(waveShader);
            obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
            mat.SetColor("_Tint",tint);
            var lamp=obj.AddComponent<Light>();lamp.color=tint;lamp.range=Mathf.Clamp(radius*2,.8f,2.6f);
            for(float t=0;t<1;t+=Time.deltaTime/1.12f){
                mat.SetFloat("_Progress",t);lamp.intensity=2.3f*Mathf.Exp(-6*t);
                yield return null;
            }
            Destroy(mat);Destroy(obj);
        }
    }
}