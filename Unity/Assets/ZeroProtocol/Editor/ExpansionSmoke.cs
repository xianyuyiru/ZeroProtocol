using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class ExpansionSmoke {
        public static void Preview(){SceneBuilder.BuildBatch();EditorApplication.isPlaying=true;}
        public static void Run(){
            EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");
            new GameObject("TemporarySmokeProbe").AddComponent<ExpansionSmokeProbe>();
            EditorApplication.isPlaying=true;
        }
    }
}
