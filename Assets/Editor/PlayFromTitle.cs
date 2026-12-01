using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
static class PlayFromTitle
{
    const string TitleScenePath = "Assets/Scenes/Title.unity";

    static PlayFromTitle()
    {
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(TitleScenePath);
    }
}
