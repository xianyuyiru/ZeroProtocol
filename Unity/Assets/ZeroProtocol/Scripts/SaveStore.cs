using System;
using System.IO;
using UnityEngine;
namespace ZeroProtocol {
    [Serializable] public sealed class SavedObject {
        public string key;
        public Vector3 position, rotation;
        public bool active;
    }
    [Serializable] public sealed class MissionSave {
        public string format;
        public int version;
        public string scene, savedUtc;
        public float remaining, pitch;
        public bool power, authorized, fan, cooling, card, pressure, bypass, secret, flashlight;
        public Vector3 playerPosition, playerRotation;
        public string[] items;
        public int[] circuit;
        public SavedObject[] pickups, drawers, lamps, carts, doors;
        public RobotSave[] robots;
    }
    // Stores values only, never transient Unity instance IDs. One manual slot plus backup.
    public static class SaveStore {
        public static string FilePath => Path.Combine(Application.persistentDataPath,"r07-mission-v2.json");
        public static bool Exists => File.Exists(FilePath);
        public static void Validate(MissionSave s,string scene) {
            if(s==null||s.format!="ZeroProtocolMission"||s.version!=2||s.scene!=scene)
                throw new InvalidDataException("Unsupported save or different map version.");
            if(!Finite(s.remaining)||s.remaining<=0||s.remaining>900||!VectorOK(s.playerPosition)||!VectorOK(s.playerRotation)||!Finite(s.pitch)||Mathf.Abs(s.pitch)>82)
                throw new InvalidDataException("Invalid player state.");
            if(s.items==null||s.circuit==null||s.circuit.Length!=9||s.pickups==null||s.drawers==null||s.lamps==null||s.carts==null||s.doors==null||s.robots==null)
                throw new InvalidDataException("Incomplete save.");
            foreach(string id in s.items)if(id!="FUSE"&&id!="KEYCARD"&&id!="ARCHIVE")throw new InvalidDataException("Unknown inventory item.");
            for(int i=0;i<9;i++) { int m=CircuitPuzzle.Solution[i];bool valid=false;for(int r=0;r<4;r++){if(s.circuit[i]==m)valid=true;m=CircuitPuzzle.RotateMask(m);}if(!valid)throw new InvalidDataException("Invalid circuit tile."); }
            if((s.authorized&&!s.power)||(s.fan&&!s.authorized)||(s.cooling&&!s.fan)||(s.card&&(!s.authorized||Array.IndexOf(s.items,"KEYCARD")<0))||(s.bypass&&!s.card)||(s.secret!=(Array.IndexOf(s.items,"ARCHIVE")>=0))||(s.power&&Array.IndexOf(s.items,"FUSE")>=0))
                throw new InvalidDataException("Inconsistent mission state.");
            foreach(var list in new[]{s.pickups,s.drawers,s.lamps,s.carts,s.doors}) {
                var keys=new System.Collections.Generic.HashSet<string>();
                foreach(var o in list)if(o==null||string.IsNullOrEmpty(o.key)||!keys.Add(o.key)||!VectorOK(o.position)||!VectorOK(o.rotation))throw new InvalidDataException("Invalid scene object.");
            }
            var robotKeys=new System.Collections.Generic.HashSet<string>();
            foreach(var r in s.robots)if(r==null||string.IsNullOrEmpty(r.key)||!robotKeys.Add(r.key)||!VectorOK(r.position)||!PatrolNavigation.InZone(r.position)||!VectorOK(r.rotation)||!VectorOK(r.lastSeen)||r.state<0||r.state>6||r.waypoint<0||r.waypoint>=6||!Finite(r.suspicion)||r.suspicion<0||r.suspicion>1||!Finite(r.stateTime)||r.stateTime<0||!Finite(r.lostTime)||r.lostTime<0||!Finite(r.startup)||r.startup<0)throw new InvalidDataException("Invalid robot state.");
        }
        static bool Finite(float n)=>!float.IsNaN(n)&&!float.IsInfinity(n);
        static bool VectorOK(Vector3 v)=>Finite(v.x)&&Finite(v.y)&&Finite(v.z)&&v.sqrMagnitude<1000000;
        public static bool Write(MissionSave data,string path,out string error) {
            try {
                Validate(data,data.scene);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temp=path+".tmp";
                File.WriteAllText(temp,JsonUtility.ToJson(data,true),System.Text.Encoding.UTF8);
                if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);
                error="";return true;
            }catch(Exception e){error="Save failed: "+e.Message;return false;}
        }
        public static bool Read(string path,string scene,out MissionSave data,out string error) {
            data=null;
            try {
                if(new FileInfo(path).Length>1024*1024)throw new InvalidDataException("Save file too large.");
                data=JsonUtility.FromJson<MissionSave>(File.ReadAllText(path));Validate(data,scene);error="";return true;
            }catch(Exception e){data=null;error="Cannot continue: "+e.Message;return false;}
        }
        public static string Key(Transform t) {string key=t.name;while(t.parent){t=t.parent;key=t.name+"/"+key;}return key;}
    }
}
