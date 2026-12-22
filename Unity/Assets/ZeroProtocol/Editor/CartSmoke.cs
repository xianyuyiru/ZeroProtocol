using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace ZeroProtocol.Editor {
    public static class CartSmoke {
        public static void Run(){EditorSceneManager.OpenScene("Assets/ZeroProtocol/Generated/Scenes/R07_Art.unity");new GameObject("CartSmokeProbe").AddComponent<CartSmokeProbe>();EditorApplication.isPlaying=true;}
    }
}
