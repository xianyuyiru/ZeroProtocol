using System;
using System.Collections.Generic;
namespace ZeroProtocol {
    // N/E/S/W = 1/2/4/8. The start and exit are outside opposite grid corners.
    public sealed class CircuitPuzzle {
        public const int Size=3;
        public static readonly int[] Solution={10,10,12,6,10,9,3,10,10};
        public int[] Masks { get; private set; }
        public CircuitPuzzle(int seed=42) {
            var random=new Random(seed); Masks=(int[])Solution.Clone();
            for(int i=0;i<Masks.Length;i++) for(int j=random.Next(1,4);j>0;j--) Masks[i]=RotateMask(Masks[i]);
            if(IsSolved()) Rotate(0);
        }
        public static int RotateMask(int m) { return ((m<<1)&15)|((m>>3)&1); }
        public void Rotate(int i) { if(i>=0&&i<Masks.Length) Masks[i]=RotateMask(Masks[i]); }
        public bool IsSolved() { return Connected(Masks); }
        public static bool Connected(int[] a) {
            if(a==null||a.Length!=9||(a[0]&8)==0||(a[8]&2)==0)return false;
            int[] bits={1,2,4,8}, dx={0,1,0,-1}, dy={-1,0,1,0};
            var queue=new Queue<int>(); var seen=new bool[9]; queue.Enqueue(0);seen[0]=true; int count=0;
            while(queue.Count>0){int i=queue.Dequeue();count++;
                for(int d=0;d<4;d++)if((a[i]&bits[d])!=0){
                    int x=i%3+dx[d], y=i/3+dy[d];
                    if(x<0||x>=3||y<0||y>=3){if((i==0&&d==3)||(i==8&&d==1))continue;return false;}
                    int j=y*3+x;if((a[j]&bits[(d+2)%4])==0)return false;
                    if(!seen[j]){seen[j]=true;queue.Enqueue(j);}
                }
            }
            return count==9;
        }
    }
}
