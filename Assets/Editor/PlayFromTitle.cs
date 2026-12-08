using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
static class PlayFromTitle
{
    const string TitleScenePath = "Assets/Scenes/Title.unity";
    const string OpenedKey = "PlayFromTitle.OpenedOnStartup";

    static PlayFromTitle()
    {
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(TitleScenePath);

        if (SessionState.GetBool(OpenedKey, false)) return;
        SessionState.SetBool(OpenedKey, true);
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorSceneManager.GetActiveScene().path == TitleScenePath) return;
            EditorSceneManager.OpenScene(TitleScenePath);
        };
    }
}
