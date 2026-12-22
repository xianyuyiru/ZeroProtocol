using System.Collections.Generic;
using UnityEngine;
namespace ZeroProtocol {
    // Small authored indoor zone. Rebuilds walkability from actual colliders, including the shutter.
    public sealed class PatrolNavigation {
        const int Width=17,Height=21;const float Step=.5f,Radius=.60f;
        readonly bool[] free=new bool[Width*Height];
        static Vector3 Point(int i)=>new Vector3(-9+(i%Width)*Step,0,9+(i/Width)*Step);
        public static bool InZone(Vector3 p)=>p.x>=-9.3f&&p.x<=-.7f&&p.z>=8.7f&&p.z<=19.3f;
        public static bool Clear(Vector3 p){
            foreach(var c in Physics.OverlapCapsule(p+Vector3.up*.80f,p+Vector3.up*1.1f,Radius,~0,QueryTriggerInteraction.Ignore))
                if(!c.GetComponentInParent<PlayerController>())return false;
            return Physics.Raycast(p+Vector3.up*.4f,Vector3.down,.8f,~0,QueryTriggerInteraction.Ignore);
        }
        int Nearest(Vector3 p){int best=-1;float distance=float.MaxValue;for(int i=0;i<free.Length;i++)if(free[i]){float d=(Point(i)-p).sqrMagnitude;if(d<distance){best=i;distance=d;}}return best;}
        public List<Vector3> Route(Vector3 from,Vector3 to){
            var result=new List<Vector3>();for(int i=0;i<free.Length;i++)free[i]=Clear(Point(i));
            int start=Nearest(from),end=Nearest(to);if(start<0||end<0)return result;
            var previous=new int[free.Length];for(int i=0;i<previous.Length;i++)previous[i]=-1;
            var queue=new Queue<int>();queue.Enqueue(start);previous[start]=start;
            while(queue.Count>0){int i=queue.Dequeue();if(i==end)break;
                foreach(int next in new[]{i-1,i+1,i-Width,i+Width}){
                    if(next<0||next>=free.Length||!free[next]||previous[next]>=0)continue;
                    if(Mathf.Abs(next%Width-i%Width)+Mathf.Abs(next/Width-i/Width)!=1)continue;
                    previous[next]=i;queue.Enqueue(next);
                }
            }
            if(previous[end]<0)return result;
            for(int i=end;;i=previous[i]){result.Add(Point(i));if(i==start)break;}result.Reverse();return result;
        }
    }
}
