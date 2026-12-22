using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace ZeroProtocol.Editor {
    public static class RobotSetup {
        const string Root="Assets/ZeroProtocol/Generated";
        static Material Material(string name,Color color,float metallic){
            string path=Root+"/Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(m,path);}m.color=color;m.SetFloat("_Metallic",metallic);m.SetFloat("_Glossiness",.65f);EditorUtility.SetDirty(m);return m;
        }
        static Transform Part(Transform root,string name,PrimitiveType type,Vector3 p,Vector3 scale,Material mat){
            var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(root,false);go.transform.localPosition=p;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(go.GetComponent<Collider>());return go.transform;
        }
        public static void AddToScene(){
            if(Object.FindFirstObjectByType<PatrolRobot>())return;
            var dark=Material("RobotGraphite",new Color(.035f,.045f,.06f),.6f);var shell=Material("RobotIvory",new Color(.60f,.66f,.66f),.5f);var amber=Material("RobotAmber",new Color(1,.52f,.06f),.25f);
            var go=new GameObject("SecurityRobot_Prototype");go.transform.position=new Vector3(-5,0,16);var r=go.AddComponent<PatrolRobot>();
            // Gameplay prototype only; final deliverable still requires a real Max source and FBX.
            Part(go.transform,"Chassis",PrimitiveType.Capsule,new Vector3(0,.45f,0),new Vector3(.61f,.29f,.63f),dark);
            Part(go.transform,"Armor",PrimitiveType.Capsule,new Vector3(0,.78f,0),new Vector3(.49f,.38f,.48f),shell);
            Part(go.transform,"Neck",PrimitiveType.Cylinder,new Vector3(0,1.08f,0),new Vector3(.15f,.16f,.15f),dark);
            Part(go.transform,"SensorHead",PrimitiveType.Sphere,new Vector3(0,1.25f,.04f),new Vector3(.54f,.31f,.38f),shell);
            Part(go.transform,"OpticalVisor",PrimitiveType.Sphere,new Vector3(0,1.25f,.18f),new Vector3(.43f,.19f,.19f),dark);
            Part(go.transform,"ScannerLens",PrimitiveType.Sphere,new Vector3(0,1.25f,.27f),new Vector3(.13f,.13f,.06f),amber);
            foreach(float x in new[]{-.30f,.30f})foreach(float z in new[]{-.20f,.20f}){
                var wheel=Part(go.transform,"Wheel",PrimitiveType.Cylinder,new Vector3(x,.24f,z),new Vector3(.28f,.06f,.28f),dark);wheel.localRotation=Quaternion.Euler(0,0,90);
                Part(go.transform,"Hub",PrimitiveType.Sphere,new Vector3(x*1.13f,.24f,z),new Vector3(.07f,.14f,.14f),amber);
            }
            var eye=new GameObject("ScannerLight");eye.transform.SetParent(go.transform,false);eye.transform.localPosition=new Vector3(0,1.25f,.31f);
            r.eyeLight=eye.AddComponent<Light>();r.eyeLight.type=LightType.Spot;r.eyeLight.range=8;r.eyeLight.spotAngle=70;r.eyeLight.intensity=2;r.eyeLight.shadows=LightShadows.Soft;r.eyeLight.enabled=false;
            r.speaker=go.AddComponent<AudioSource>();r.speaker.playOnAwake=false;r.speaker.spatialBlend=1;r.speaker.volume=.4f;r.speaker.maxDistance=12;r.warningSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/ZeroProtocol/Audio/Alarm.wav");
            // No solid body collider: the unit can never physically pin the player in a doorway.
            var hit=go.AddComponent<CapsuleCollider>();hit.center=Vector3.up*.75f;hit.height=1.5f;hit.radius=.30f;hit.isTrigger=true;
        }
        public static void Build(){
            EditorSceneManager.OpenScene(Root+"/Scenes/R07_Art.unity");AddToScene();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());Debug.Log("ROBOT_SETUP_SAVED gameplay root present; inspect model source separately");
        }
        public static void Review(){
            Build();System.IO.Directory.CreateDirectory("ReviewEvidence");
            var cam=GameObject.Find("PlayerCamera").GetComponent<Camera>();cam.transform.position=new Vector3(-6.7f,1.7f,17.5f);cam.transform.LookAt(new Vector3(-5,.85f,16));
            var rt=new RenderTexture(1280,720,24);var prior=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();System.IO.File.WriteAllBytes("ReviewEvidence/robot-editor-render.png",image.EncodeToPNG());
            cam.targetTexture=null;RenderTexture.active=prior;Object.DestroyImmediate(image);Object.DestroyImmediate(rt);Debug.Log("ROBOT_EDITOR_RENDER_SAVED not a manual Play screenshot");
        }
    }
}
