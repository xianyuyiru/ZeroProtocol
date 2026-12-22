using UnityEngine;

namespace ZeroProtocol {
    public sealed partial class PlayerController {
        [Header("Movement audio")]
        [Range(0f,1f)] public float footVolume=.285f, jumpVolume=.38f, landingVolume=.56f;
        AudioSource feet;
        readonly AudioClip[] boots=new AudioClip[8];
        AudioClip pushOff, touchDown;
        Vector3 previousFeet;
        float distanceToStep, stoppedFor, airborneTime, fastestFall, settle;
        bool inAir, moving;
        int footIndex;

        // Hard floor: a padded heel impact, a quieter toe contact and a short sole scuff.
        // Excite damped resonances with filtered noise, rather than a sustained pitch.
        static AudioClip MakeContact(string label,int seed,bool run,bool jump,bool land){
            const int hz=24000;
            var rng=new System.Random(seed);
            float variation=.95f+.10f*(float)rng.NextDouble();
            float toeTime=(land ? .046f:run ? .054f:.084f)*variation;
            var samples=new float[(int)(hz*(land ? .46f:.32f))];
            float bass=0,mid=0,high=0,peak=.001f,soft=0,sole=0;
            for(int i=0;i<samples.Length;i++){
                float t=(float)i/hz, w=2*Mathf.PI*t*variation;
                float n=(float)(rng.NextDouble()*2-1);
                bass+=.042f*(n-bass);mid+=.21f*(n-mid);high+=.73f*(n-high);
                float heel=(1-Mathf.Exp(-340*t))*Mathf.Exp(-(land?14:29)*t);
                float x=Mathf.Max(0,t-toeTime);
                float toe=(1-Mathf.Exp(-230*x))*Mathf.Exp(-36*x);
                float rub=Mathf.Sin(Mathf.PI*Mathf.Clamp01(t/(jump ? .245f:.155f)));
                float grain=.45f+.25f*Mathf.Sin(51*w)+.17f*Mathf.Sin(87*w)+.13f*Mathf.Sin(139*w);
                float scuff=(high-mid)*rub*rub*grain;
                float thump=bass*2.6f+.30f*Mathf.Sin((land?69:94)*w+1.2f*(1-Mathf.Exp(-65*t)))+.11f*Mathf.Sin(174*w);
                float sound=heel*(thump+.26f*(mid-bass)) + toe*(1.15f*bass+.38f*mid) + .082f*scuff;
                sound+=.022f*(Mathf.Sin(371*w)+.5f*Mathf.Sin(782*w))*Mathf.Exp(-22*t);
                if(jump)sound=heel*.52f*bass+rub*rub*(.29f*(mid-bass)+.13f*scuff+.13f*mid);
                if(land)sound+=toe*(1.45f*bass+.18f*Mathf.Sin(82*w));
                soft+=(jump ? .48f:.23f)*(sound-soft);sole+=.32f*(soft-sole);
                samples[i]=(sole*.90f+soft*.1f)*Mathf.Min(1,t*350)*Mathf.Min(1,(samples.Length-i)/300f);
                peak=Mathf.Max(peak,Mathf.Abs(samples[i]));
            }
            for(int i=0;i<samples.Length;i++)samples[i]*=.69f/peak;
            var clip=AudioClip.Create(label,samples.Length,1,hz,false);
            clip.SetData(samples,0);return clip;
        }
        void PrepareFeet(){
            feet=gameObject.AddComponent<AudioSource>();
            feet.playOnAwake=false;feet.spatialBlend=0;feet.priority=85;
            for(int i=0;i<boots.Length;i++)boots[i]=MakeContact("Sole"+i,103+i*37,i>=4,false,false);
            pushOff=MakeContact("PushOff",811,false,true,false);
            touchDown=MakeContact("Landing",863,false,false,true);
            ResetFeet();
        }
        void ResetFeet(){
            previousFeet=body.position;moving=inAir=false;
            airborneTime=fastestFall=settle=stoppedFor=0;
            if(feet)feet.Stop();
        }
        void FootSound(AudioClip clip,float volume,float pitch,float pan){
            feet.panStereo=pan;feet.pitch=pitch;
            feet.PlayOneShot(clip,volume);
        }
        void TrackFeet(bool grounded,bool jumping,float vertical,bool canWalk){
            Vector3 displacement=body.position-previousFeet;previousFeet=body.position;
            float dt=Time.fixedDeltaTime;
            settle=Mathf.Max(0,settle-dt);
            if(jumping){
                inAir=true;moving=false;airborneTime=fastestFall=0;
                feet.Stop();FootSound(pushOff,jumpVolume,1,0);return;
            }
            if(!grounded || vertical>.35f || (inAir && vertical<-.55f)){
                inAir=true;airborneTime+=dt;
                fastestFall=Mathf.Max(fastestFall,-vertical);
                return;
            }
            if(inAir){
                if(airborneTime>.1f && fastestFall>1.15f){
                    float load=Mathf.InverseLerp(1.15f,4.2f,fastestFall);
                    FootSound(touchDown,landingVolume*Mathf.Lerp(.55f,1,load),1.06f-.13f*load,0);
                    moving=false;settle=.14f;
                }
                inAir=false;airborneTime=fastestFall=0;
            }
            displacement.y=0;
            float meters=displacement.magnitude;
            if(!canWalk||settle>0||move.sqrMagnitude<.01f||meters<.25f*dt||meters>runSpeed*dt*1.7f){
                stoppedFor+=dt;if(stoppedFor>.10f)moving=false;
                return;
            }
            stoppedFor=0;
            bool running=sprint && meters/dt>walkSpeed*1.06f;
            float stride=running?1.72f:1.43f;
            if(!moving){moving=true;distanceToStep=stride*.28f;}
            distanceToStep-=meters;
            if(distanceToStep>0)return;
            distanceToStep+=stride;
            int index=footIndex++ & 3;
            bool left=(index&1)==0;
            FootSound(boots[index+(running?4:0)],footVolume*(running?1.21f:1)*(left ? .96f:1),
                (left ? .978f:1.024f)+(running ? .065f:0),left?-.085f:.085f);
        }
        void OnDestroy(){
            foreach(var clip in boots)if(clip)Destroy(clip);
            if(pushOff)Destroy(pushOff);
            if(touchDown)Destroy(touchDown);
        }
    }
}