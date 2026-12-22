#if UNITY_EDITOR
using System;
using UnityEngine;
namespace ZeroProtocol {
    // Added only by the editor test entrypoint; never saved in the release scene.
    public sealed class ExpansionSmokeProbe:MonoBehaviour {
        int step;float since;Vector3 gateStart;
        void Start(){since=Time.unscaledTime;}
        void Require(bool value,string message){if(!value)throw new Exception(message);Debug.Log("SMOKE PASS: "+message);}
        void Update(){try{Tick();}catch(Exception ex){Debug.LogError("SMOKE FAIL: "+ex);UnityEditor.EditorApplication.Exit(2);}}
        void Tick(){
            var g=GameSession.Instance;if(!g)return;
            float elapsed=Time.unscaledTime-since;
            if(step==0&&elapsed>1){g.Begin();Require(g.GetComponent<IntroSequence>().IsPlaying,"intro started");since=Time.unscaledTime;step=1;}
            else if(step==1&&elapsed>3){Require(g.State==GameSession.Phase.Menu&&g.Remaining==900,"intro does not consume mission timer");step=2;}
            else if(step==2&&elapsed>13){
                Require(g.State==GameSession.Phase.Playing&&!g.GetComponent<IntroSequence>().IsPlaying,"intro completes and restores control");
                var player=GameObject.Find("Player");Require(player.transform.position.y>-.1f&&player.transform.position.y<.2f,"spawn settles on observation floor");
                var gate=GameObject.Find("ArchivePowerShutter");gateStart=gate.transform.position;
                var terminal=UnityEngine.Object.FindFirstObjectByType<ArchiveTerminal>();terminal.Use(g);Require(!g.Has("ARCHIVE"),"unpowered archive rejects interaction");
                // Explicit fixture setup, not a claimed player completion.
                g.Pick("FUSE");for(int i=0;i<9;i++)for(int j=0;j<4&&g.Circuit.Masks[i]!=CircuitPuzzle.Solution[i];j++)g.Circuit.Rotate(i);
                g.RestorePower();Require(g.Power&&!g.Has("FUSE"),"power fixture consumes fuse");since=Time.unscaledTime;step=3;
            }else if(step==3&&elapsed>4){
                Require(GameObject.Find("ArchivePowerShutter").transform.position.y>gateStart.y+2.5f,"powered shutter physically opens");
                var terminal=UnityEngine.Object.FindFirstObjectByType<ArchiveTerminal>();terminal.Use(g);Require(g.Secret&&g.Has("ARCHIVE")&&g.Modal=="Evidence","incident recorder opens evidence and awards archive");
                g.SetModal("");terminal.Use(g);int count=0;foreach(var item in g.Items)if(item=="ARCHIVE")count++;Require(count==1,"archive cannot duplicate");
                Debug.Log("EXPANSION_SMOKE_COMPLETE (fixture-based, not manual gameplay)");UnityEditor.EditorApplication.Exit(0);step=4;
            }
        }
    }
}
#endif
