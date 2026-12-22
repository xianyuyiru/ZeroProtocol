using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class LaboratorySmoke {
        public static void BuildAndRun(){LaboratoryValidation.Build();Run();}
        public static void Run(){EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");new GameObject("LaboratorySmokeProbe").AddComponent<LaboratorySmokeProbe>();EditorApplication.isPlaying=true;}
    }
}
