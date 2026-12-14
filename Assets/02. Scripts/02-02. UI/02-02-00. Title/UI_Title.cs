using UnityEngine;
using UnityEngine.UI;
using VInspector;

/// <summary>
/// 타이틀 화면입니다(개발 기획서 v1.17 1장 0-0, 피그마 T01~T09). 버튼 넷을 배선하고 두 팝업을 엽니다.
/// 홈으로 들어가는 일은 TitleGameEntry가, 슬롯과 언어 창 안의 일은 각 팝업이 맡습니다.
/// </summary>
public class UI_Title : MonoBehaviour
{
    [Foldout("Hierarchy")]
    [Header("Menu")]
    [SerializeField]
    private Button _newGameButton;

    [SerializeField]
    private Button _loadButton;

    [SerializeField]
    private Button _exitButton;

    [SerializeField]
    private Button _languageButton;

    [SerializeField]
    private TitleGameEntry _gameEntry;

    /// <summary>
    /// 씬에 둔 팝업을 씬의 이 화면 인스턴스에서 연결합니다(UI_Home의 종료 팝업과 같은 방식).
    /// </summary>
    [Foldout("Hierarchy")]
    [Header("Popups")]
    [SerializeField]
    private UI_TitleSaveSlotPopup _saveSlotPopup;

    [SerializeField]
    private UI_TitleLanguagePopup _languagePopup;

    private void Start()
    {
        InitButtons();
    }

    private void OnDestroy()
    {
        _saveSlotPopup.OnSlotSelected -= HandleSlotSelected;
    }

    private void InitButtons()
    {
        _newGameButton.onClick.AddListener(StartNewGame);
        _loadButton.onClick.AddListener(OpenSaveSlotPopup);
        _exitButton.onClick.AddListener(GameQuitter.Quit);
        _languageButton.onClick.AddListener(OpenLanguagePopup);
        _saveSlotPopup.OnSlotSelected += HandleSlotSelected;
    }

    /// <summary>
    /// 빈 칸이 없으면 불러오기 창을 열어 기존 칸을 고르게 합니다(검수 1 Q2 답).
    /// </summary>
    private void StartNewGame()
    {
        if (_gameEntry.IsEntering)
        {
            return;
        }

        if (_gameEntry.HasCreatedSlot)
        {
            _gameEntry.RetryCreatedSlot();
            return;
        }

        if (SaveSlotQuery.TryFindEmptySlot(_saveSlotPopup.SlotCount, out int emptySlot))
        {
            _gameEntry.StartNewGame(emptySlot);
            return;
        }

        OpenSaveSlotPopup();
    }

    /// <summary>
    /// 빈 칸은 그 칸에 새 게임을, 사용 중인 칸은 그 진행도로 들어가고, 읽지 못한 칸은 안내만 합니다.
    /// </summary>
    private void HandleSlotSelected(SaveSlotSummary summary)
    {
        switch (summary.State)
        {
            case ESaveSlotState.EMPTY:
                _gameEntry.StartNewGame(summary.Slot);
                break;
            case ESaveSlotState.USED:
                _gameEntry.LoadSlot(summary.Slot);
                break;
            default:
                _gameEntry.ShowBrokenSlot();
                break;
        }
    }

    private void OpenSaveSlotPopup()
    {
        OpenPopup(_saveSlotPopup);
    }

    private void OpenLanguagePopup()
    {
        OpenPopup(_languagePopup);
    }

    /// <summary>
    /// 팝업 스택은 PersistentScene의 UIManager가 들고 있어, 이 화면만 단독으로 열면 없을 수 있습니다.
    /// </summary>
    private static void OpenPopup(UI_Popup popup)
    {
        if (UIManager.Instance == null)
        {
            return;
        }

        UIManager.Instance.OpenPopup(popup);
    }
}
