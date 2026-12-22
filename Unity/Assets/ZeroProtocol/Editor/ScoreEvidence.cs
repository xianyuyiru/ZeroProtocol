using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    // Reports actual serialized scene bindings; does not award marks or certify authorship.
    public static class ScoreEvidence {
        public static void Run(){
            EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");
            var report=new StringBuilder("Scene resource usage audit. Not visual quality or student authorship acceptance.\n");
            var renderers=UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None);
            int textures=0;
            foreach(string path in Directory.GetFiles("Assets/ZeroProtocol/Textures","*.png")){
                var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path.Replace('\\','/'));
                var used=renderers.Where(r=>r.sharedMaterials.Any(m=>m&&m.mainTexture==texture)).ToArray();
                report.AppendLine(Path.GetFileName(path)+" rendererCount="+used.Length);
                foreach(var r in used.Take(8))report.AppendLine("  "+SaveStore.Key(r.transform));
                if(used.Length>0)textures++;
            }
            int prefabs=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Count(t=>PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject));
            report.AppendLine("Prefab instance roots (including imported models): "+prefabs);
            var lamps=UnityEngine.Object.FindObjectsByType<LampSwitch>(FindObjectsSortMode.None);
            var fans=UnityEngine.Object.FindObjectsByType<FanMotor>(FindObjectsSortMode.None);
            var cooling=UnityEngine.Object.FindObjectsByType<CoolingFeedback>(FindObjectsSortMode.None);
            var players=UnityEngine.Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            bool bound=lamps.Length>0&&lamps.All(x=>x.lamp)&&fans.Length>0&&fans.All(x=>x.rotor)&&cooling.Length>0&&cooling.All(x=>x.steam&&x.status)&&players.Length==1&&players[0].view&&players[0].GetComponent<Rigidbody>()&&players[0].GetComponent<Collider>();
            report.AppendLine("A/B/C equipment and player component references valid: "+bound);
            report.AppendLine("PressureSensor components: "+UnityEngine.Object.FindObjectsByType<PressureSensor>(FindObjectsSortMode.None).Length);
            Directory.CreateDirectory("ReviewEvidence");File.WriteAllText("ReviewEvidence/score-resource-audit.txt",report.ToString());
            if(textures<4||prefabs<1||!bound)throw new Exception("Required resource or component evidence missing; inspect audit report");
            Debug.Log("SCORE_RESOURCE_AUDIT_PASS: used textures="+textures+"; binding audit only, not full grading acceptance");
        }
    }
}
