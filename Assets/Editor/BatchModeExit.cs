#if UNITY_EDITOR
using UnityEditor;

public static class BatchModeExit
{
    public static void Exit()
    {
        EditorApplication.Exit(0);
    }
}
#endif
