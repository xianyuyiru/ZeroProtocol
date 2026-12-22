using UnityEngine;
namespace ZeroProtocol {
    // Synthesize short mechanical sounds once per scene, without external samples.
    public sealed partial class LabFeedback : MonoBehaviour {
        GameSession game;
        Material plume;
        void SetupMist(CoolingFeedback unit){
            if(!unit||!unit.steam)return;
            var shader=Resources.Load<Shader>("LabParticle");
            var mist=unit.steam;
            if(shader){
                plume=new Material(shader);
                mist.GetComponent<ParticleSystemRenderer>().sharedMaterial=plume;
            }
            var box=unit.GetComponent<Collider>().bounds;
            mist.transform.position=box.center+new Vector3(0,-.33f,-box.extents.z-.07f);
            mist.transform.rotation=Quaternion.LookRotation(new Vector3(0,.42f,-1));
            var main=mist.main;
            main.startSize=new ParticleSystem.MinMaxCurve(.12f,.21f);
            main.startLifetime=.85f;main.startSpeed=.62f;
            main.startColor=new Color(.58f,.92f,1,.55f);
            var cone=mist.shape;cone.angle=18;cone.radius=.055f;
            var emission=mist.emission;emission.rateOverTime=58;
            var size=mist.sizeOverLifetime;size.enabled=true;
            size.size=new ParticleSystem.MinMaxCurve(1f,AnimationCurve.Linear(0,.55f,1,2.8f));
            var tint=mist.colorOverLifetime;tint.enabled=true;
            var fade=new Gradient();
            fade.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
              new[]{new GradientAlphaKey(.2f,0),new GradientAlphaKey(.85f,.22f),new GradientAlphaKey(0,1)});
            tint.color=fade;
        }
        AudioSource fan, cooling;
        AudioClip impact, slide;
        Transform player;
        static AudioClip Sound(string id, float seconds, int kind) {
            const int rate=24000;
            float[] data=new float[Mathf.RoundToInt(seconds*rate)];
            var rng=new System.Random(154+kind);
            float low=0;
            for(int i=0;i<data.Length;i++){
                float t=(float)i/rate, w=2*Mathf.PI*t, n=(float)rng.NextDouble()*2-1;
                low+=.16f*(n-low);
                float fade=Mathf.Min(1,Mathf.Min(t*400,(seconds-t)*70));
                switch(kind){
                    case 0: // Two damped metal resonances and a latch click
                        float click=t-.115f;
                        data[i]=fade*(Mathf.Exp(-10*t)*(.48f*Mathf.Sin(102*w)+.25f*Mathf.Sin(367*w)+.14f*Mathf.Sin(921*w))+
                            .45f*n*Mathf.Exp(-45*t)+(click>0?.38f*Mathf.Exp(-34*click)*(Mathf.Sin(1490*w)+low):0));break;
                    case 1:data[i]=fade*(low*.55f+.065f*Mathf.Sin(190*w+8*Mathf.Sin(4*w))+.45f*Mathf.Exp(-55*Mathf.Abs(t-.38f))*Mathf.Sin(120*w));break;
                    case 3:data[i]=fade*(.25f*Mathf.Sin(94*w)+.115f*Mathf.Sin(188*w)+low*.48f)*(.8f+.18f*Mathf.Sin(7*w));break;
                    default:data[i]=fade*(.35f*low+.18f*n)*(.85f+.13f*Mathf.Sin(2*w));break;
                }
            }
            var clip=AudioClip.Create(id,data.Length,1,rate,false);clip.SetData(data,0);return clip;
        }
        AudioSource Loop(Component device,int kind){
            if(!device)return null;
            var src=device.gameObject.AddComponent<AudioSource>();
            src.clip=Sound(kind==3?"VentMotor":"CoolantHiss",3,kind);
            src.playOnAwake=false;src.loop=true;src.spatialBlend=1;src.minDistance=2;src.maxDistance=10;
            src.rolloffMode=AudioRolloffMode.Linear;src.volume=0;return src;
        }
        void Start(){
            game=GetComponent<GameSession>();BeginScore();SetupMist(FindFirstObjectByType<CoolingFeedback>());
            impact=Sound("CartLatch",.65f,0);slide=Sound("DrawerRails",.48f,1);
            fan=Loop(FindFirstObjectByType<FanMotor>(),3);cooling=Loop(FindFirstObjectByType<CoolingFeedback>(),4);
            var pc=FindFirstObjectByType<PlayerController>();
            if(pc)player=pc.transform;
        }
        static void Drive(AudioSource src,float target){
            if(!src)return;
            if(target>0&&!src.isPlaying)src.Play();
            src.volume=Mathf.MoveTowards(src.volume,target,Time.unscaledDeltaTime*1.4f);
            if(src.volume==0&&src.isPlaying)src.Stop();
        }
        void Update(){
            Mix();
            bool active=game.State==GameSession.Phase.Playing&&game.Modal!="Pause";
            Drive(fan,active&&game.FanOn ? .44f:0);Drive(cooling,active&&game.Cooling ? .42f:0);
        }
        public void Slide(){if(game.audioSource)game.audioSource.PlayOneShot(slide,.65f);}
        public void Latch(Vector3 point){
            if(game.audioSource)game.audioSource.PlayOneShot(impact,.82f);
            var mist=FindFirstObjectByType<CoolingFeedback>();
            if(!mist||!mist.steam)return;
            Pulse(point+new Vector3(-.92f,-.455f,0),Quaternion.Euler(90,0,0),1.86f,new Color(1,.32f,.025f));
            var burst=Instantiate(mist.steam,point+new Vector3(-1f,-.42f,0),Quaternion.identity);
            burst.name="PressureSparks";burst.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=burst.main; main.loop=false;main.gravityModifier=1.05f;main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=burst.emission;emission.enabled=false;
            var shape=burst.shape;shape.enabled=false;
            var scale=burst.sizeOverLifetime;scale.enabled=false;var life=burst.colorOverLifetime;life.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(new Color(1,.55f,.05f),.4f),new GradientColorKey(new Color(1,.14f,0),1)},
                new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(1,.4f),new GradientAlphaKey(0,1)});
            life.color=gradient;
            var renderer=burst.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.velocityScale=.038f;renderer.lengthScale=1.2f;
            burst.Play();
            for(int i=0;i<56;i++){
                float angle=i*2.39996f;float side=i%2==0?1:-1;
                var v=new Vector3(-.6f+Mathf.Cos(angle)*1.25f,1.35f+(i%9)*.24f,side*(.55f+Mathf.Sin(angle)*.92f));
                burst.Emit(new ParticleSystem.EmitParams{position=burst.transform.position+Vector3.forward*(side*.53f),velocity=v,startColor=Color.white,startSize=.05f+.007f*(i%4),startLifetime=.35f+.04f*(i%8)},1);
            }
            var flash=burst.gameObject.AddComponent<Light>();flash.color=new Color(1,.6f,.15f);flash.range=2.1f;flash.intensity=4;
            Destroy(flash,.12f);Destroy(burst.gameObject,1);
        }
        void OnDestroy(){
            if(fan)Destroy(fan.clip);if(cooling)Destroy(cooling.clip);
            Destroy(plane);Destroy(plume);Destroy(impact);Destroy(slide);
        }
    }
}
