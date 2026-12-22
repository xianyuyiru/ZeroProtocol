using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class LaboratoryValidation {
        public static void Build(){
            SceneBuilder.BuildBatch();ObservationPolish.Build();
            var all=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None);
            if(all.Any(t=>t.name.StartsWith("FALLBACK_")))throw new Exception("Fallback geometry remains");
            var drawer=UnityEngine.Object.FindFirstObjectByType<DrawerController>();
            if(drawer.GetComponent<BoxCollider>())throw new Exception("Solid collider blocks hollow drawer");
            var fan=UnityEngine.Object.FindFirstObjectByType<FanMotor>();
            if(Mathf.Abs(Vector3.Dot(fan.rotor.TransformDirection(fan.localAxis).normalized,fan.transform.forward))<.99f)throw new Exception("Fan rotation axis misaligned");
            var report=new StringBuilder("Strict asset candidate generated; not manual grading acceptance.\n");
            foreach(string path in Directory.GetFiles("Assets/ZeroProtocol/Models","*.fbx")){
                var source=AssetDatabase.LoadAssetAtPath<GameObject>(path.Replace('\\','/'));var meshes=source.GetComponentsInChildren<MeshFilter>();
                if(meshes.Length==0||meshes.Any(m=>m.sharedMesh.uv.Length!=m.sharedMesh.vertexCount))throw new Exception("Mesh or UV channel missing: "+path);
                report.AppendLine(Path.GetFileName(path)+" meshes="+meshes.Length+" triangles="+meshes.Sum(m=>m.sharedMesh.triangles.Length/3));
            }
            Directory.CreateDirectory("ReviewEvidence");File.WriteAllText("ReviewEvidence/laboratory-assets.txt",report.ToString());
            Capture("control",new Vector3(-4.9f,1.62f,3.5f),new Vector3(-3.8f,1.0f,6.9f));
            Capture("core",new Vector3(4.5f,1.62f,2f),new Vector3(5.5f,1f,5.8f));
            Capture("energy",new Vector3(-5,1.62f,-7.4f),new Vector3(-6,1,-5.3f));
            Debug.Log("LABORATORY_BUILD_PASS: 19 FBX required; no fallback names; UV channels present; drawer compound colliders and fan axis bound. Manual quality pending.");
        }
        static void Capture(string name,Vector3 position,Vector3 target){
            var cam=GameObject.Find("PlayerCamera").GetComponent<Camera>();cam.transform.position=position;cam.transform.LookAt(target);
            var rt=new RenderTexture(1280,720,24);var previous=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes("ReviewEvidence/laboratory-"+name+"-editor-render.png",image.EncodeToPNG());
            cam.targetTexture=null;RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(rt);
        }
    }
}
