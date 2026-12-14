using UnityEngine;

/// <summary>
/// 게임을 끝냅니다. 에디터에서는 Application.Quit이 아무 일도 하지 않아 재생 모드를 대신 멈춥니다.
/// </summary>
public static class GameQuitter
{
    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
