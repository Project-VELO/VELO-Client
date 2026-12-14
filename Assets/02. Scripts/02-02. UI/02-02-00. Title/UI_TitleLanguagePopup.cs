using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using VInspector;

/// <summary>
/// 타이틀의 언어 창(T05, T08, T09)입니다. 후보를 누르면 고른 값만 바꾸고, '저장 및 적용'에서만 언어를 확정합니다.
/// 누르는 즉시 바꾸는 UI_LanguageSelector와 흐름이 달라 따로 둡니다. Esc로 닫으면 고른 값은 버립니다.
/// </summary>
public class UI_TitleLanguagePopup : UI_Popup
{
    [Foldout("Hierarchy")]
    [SerializeField]
    private List<UI_TitleLanguageButton> _languageButtons = new List<UI_TitleLanguageButton>();

    [SerializeField]
    private Button _applyButton;

    private ELanguage _selectedLanguage;

    protected override void Awake()
    {
        base.Awake();

        for (int i = 0; i < _languageButtons.Count; i++)
        {
            _languageButtons[i].OnClicked += SetSelectedLanguage;
        }

        _applyButton.onClick.AddListener(Apply);
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _languageButtons.Count; i++)
        {
            _languageButtons[i].OnClicked -= SetSelectedLanguage;
        }

        _applyButton.onClick.RemoveListener(Apply);
    }

    public override async UniTask OpenAsync()
    {
        SetSelectedLanguage(LanguageSetting.Current);
        await base.OpenAsync();
    }

    private void SetSelectedLanguage(ELanguage language)
    {
        _selectedLanguage = language;
        RefreshSelection();
    }

    private void RefreshSelection()
    {
        for (int i = 0; i < _languageButtons.Count; i++)
        {
            _languageButtons[i].SetSelected(_languageButtons[i].Language == _selectedLanguage);
        }
    }

    /// <summary>
    /// 언어를 바꾸면 LanguageChangeRefresher가 떠 있는 화면 글자를 다시 맞춥니다.
    /// </summary>
    private void Apply()
    {
        LanguageSetting.Set(_selectedLanguage);
        RequestClose();
    }
}
