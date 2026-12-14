using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

/// <summary>
/// 타이틀에서 홈으로 들어가는 두 길(새 게임, 슬롯 불러오기)입니다(R3). 슬롯을 고르고 세션 값을 비운 뒤 홈을 올립니다.
/// 연달아 눌러도 슬롯이 두 번 생기거나 홈을 두 번 올리지 않게 진입 중에는 막습니다(R30).
/// </summary>
public class TitleGameEntry : MonoBehaviour
{
    private const int NO_CREATED_SLOT = 0;

    private bool _isEntering;

    // 새 게임으로 만든 뒤 홈에 들어가지 못한 슬롯입니다. 타이틀 씬이 내려가면 이 객체와 함께 사라집니다.
    private int _createdSlot = NO_CREATED_SLOT;

    public bool IsEntering => _isEntering;

    public bool HasCreatedSlot => SavePaths.FIRST_SLOT <= _createdSlot;

    /// <summary>
    /// 저장에 실패하면 SaveFailureNotifier가 안내를 띄우고 타이틀에 남습니다.
    /// </summary>
    public void StartNewGame(int slot)
    {
        if (_isEntering)
        {
            return;
        }

        if (!PlayerDataProvider.Instance.StartNewGame(slot))
        {
            return;
        }

        _createdSlot = slot;
        EnterHome();
    }

    /// <summary>
    /// 홈 진입이 실패한 뒤 새 게임을 다시 누르면 빈 칸을 또 쓰지 않고 이미 만든 슬롯으로 다시 들어갑니다.
    /// </summary>
    public void RetryCreatedSlot()
    {
        if (_isEntering || !HasCreatedSlot)
        {
            return;
        }

        EnterHome();
    }

    public void LoadSlot(int slot)
    {
        if (_isEntering)
        {
            return;
        }

        if (!PlayerDataProvider.Instance.TrySelectSlot(slot))
        {
            ShowError(ErrorMessages.SAVE_LOAD_FAILED);
            return;
        }

        _createdSlot = NO_CREATED_SLOT;
        EnterHome();
    }

    /// <summary>
    /// 읽지 못한 슬롯입니다. 덮어쓰지 않고 안내만 합니다(R17).
    /// </summary>
    public void ShowBrokenSlot()
    {
        ShowError(ErrorMessages.SAVE_LOAD_FAILED);
    }

    private void EnterHome()
    {
        _isEntering = true;
        PlayerDataResetter.ClearSessionContexts();
        EnterHomeAsync(this.GetCancellationTokenOnDestroy()).Forget();
    }

    /// <summary>
    /// 홈이 올라오면 타이틀 씬이 내려가 이 객체도 사라지므로, 돌아와서 타이틀이 남아 있을 때만 실패로 봅니다.
    /// </summary>
    private async UniTaskVoid EnterHomeAsync(CancellationToken cancellationToken)
    {
        SceneTransitionManager transitionManager = SceneTransitionManager.Instance;

        try
        {
            if (transitionManager != null)
            {
                await transitionManager.LoadSceneAsync(ESceneNames.HomeScene, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // 홈이 올라와 타이틀 씬이 내려간 것뿐입니다.
            return;
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            _isEntering = false;
        }

        if (transitionManager == null || !IsHomeLoaded(transitionManager))
        {
            ShowError(ErrorMessages.HOME_LOAD_FAILED);
        }
    }

    private static bool IsHomeLoaded(SceneTransitionManager transitionManager)
    {
        string current = transitionManager.CurrentLoadedSubScene;
        return !string.IsNullOrEmpty(current) && SceneTransitionManager.CleanSceneName(current) == nameof(ESceneNames.HomeScene);
    }

    private static void ShowError(string message)
    {
        if (UIManager.Instance == null)
        {
            return;
        }

        UIManager.Instance.OpenErrorPopup(message);
    }
}
