using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class RobotArtSetup {
        const string Root="Assets/ZeroProtocol/Generated";
        static Material Finish(string name,Color color,float metal,float smooth){
            string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}m.color=color;m.SetFloat("_Metallic",metal);m.SetFloat("_Glossiness",smooth);EditorUtility.SetDirty(m);return m;
        }
        static Bounds Bounds(GameObject model){var rs=model.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);return b;}
        public static void Apply(){
            var robot=UnityEngine.Object.FindFirstObjectByType<PatrolRobot>();if(!robot)throw new Exception("Robot gameplay root missing");
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ZeroProtocol/Models/Robot/SecurityRobot.fbx");if(!asset)throw new Exception("Real Max FBX missing; no fallback allowed");
            foreach(var child in robot.transform.Cast<Transform>().ToArray())if(child.gameObject!=robot.eyeLight.gameObject)UnityEngine.Object.DestroyImmediate(child.gameObject);
            var wrapper=new GameObject("RobotVisual");wrapper.transform.SetParent(robot.transform,false);
            var model=(GameObject)PrefabUtility.InstantiatePrefab(asset);model.transform.SetParent(wrapper.transform,false);
            var lens=model.GetComponentsInChildren<Renderer>().Single(r=>r.name=="ScannerLens");var head=model.GetComponentsInChildren<Renderer>().Single(r=>r.name=="SensorHousing");
            Vector3 direction=robot.transform.InverseTransformDirection(lens.bounds.center-head.bounds.center);float yaw=Mathf.Atan2(direction.x,direction.z)*Mathf.Rad2Deg;wrapper.transform.localRotation=Quaternion.Euler(0,-yaw,0);
            var bounds=Bounds(model);wrapper.transform.localScale=Vector3.one*(1.45f/bounds.size.y);
            bounds=Bounds(model);Vector3 shift=robot.transform.position-new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);wrapper.transform.position+=shift;
            var shell=Finish("RobotShellFinal",new Color(.30f,.38f,.40f),.55f,.42f);var dark=Finish("RobotDarkFinal",new Color(.018f,.026f,.035f),.15f,.26f);
            var steel=Finish("RobotSteelFinal",new Color(.43f,.48f,.51f),.75f,.48f);var warning=Finish("RobotWarningFinal",new Color(.92f,.49f,.07f),.3f,.35f);var optics=Finish("RobotLensFinal",new Color(1,.22f,.025f),.15f,.65f);
            optics.EnableKeyword("_EMISSION");optics.SetColor("_EmissionColor",new Color(1,.19f,.015f)*1.6f);
            foreach(var r in model.GetComponentsInChildren<Renderer>()){var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++){string n=mats[i]?mats[i].name:"";mats[i]=n.Contains("Shell")?shell:n.Contains("Steel")?steel:n.Contains("Warning")?warning:n.Contains("Lens")?optics:dark;}r.sharedMaterials=mats;}
            robot.eyeLight.transform.position=lens.bounds.center+robot.transform.forward*.03f;
            if(!robot.GetComponent<RobotWheelVisual>())robot.gameObject.AddComponent<RobotWheelVisual>();
            var meshes=model.GetComponentsInChildren<MeshFilter>();int vertices=meshes.Sum(m=>m.sharedMesh.vertexCount),triangles=meshes.Sum(m=>m.sharedMesh.triangles.Length/3);
            int wheels=model.GetComponentsInChildren<Transform>().Count(t=>t.name.StartsWith("WheelPivot_"));
            if(wheels!=4)throw new Exception("Expected four imported wheel pivots");
            if(meshes.Any(m=>m.sharedMesh.uv.Length!=m.sharedMesh.vertexCount))throw new Exception("Missing imported UV channel");
            bounds=Bounds(model);Directory.CreateDirectory("ReviewEvidence");File.WriteAllText("ReviewEvidence/robot-fbx-import.txt","Source: actual 3ds Max 2022 FBX\nMeshes: "+meshes.Length+"\nVertices: "+vertices+"\nTriangles: "+triangles+"\nWheel pivots: "+wheels+"\nBounds meters: "+bounds.size+"\nUV0 present on all meshes (not a manual UV quality acceptance)\n");
            Debug.Log("ROBOT_FBX_APPLIED meshes="+meshes.Length+" wheels="+wheels+" triangles="+triangles+" bounds="+bounds.size);
        }
        public static void Build(){EditorSceneManager.OpenScene(Root+"/Scenes/R07_Art.unity");Apply();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());}
        public static void Review(){Build();RobotSetup.Review();}
    }
}
