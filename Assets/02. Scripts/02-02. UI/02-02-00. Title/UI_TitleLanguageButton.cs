using System;
using UnityEngine;
using UnityEngine.UI;
using VInspector;

/// <summary>
/// 언어 창의 언어 버튼 하나(T08)입니다. 누름을 알리고, 고른 버튼만 선택 표시를 켭니다.
/// </summary>
public class UI_TitleLanguageButton : MonoBehaviour
{
    public Action<ELanguage> OnClicked;

    [Foldout("Hierarchy")]
    [SerializeField]
    private Button _button;

    /// <summary>
    /// 그림의 보라 강조입니다. 색은 기획자 입력이라 켜고 끄기만 합니다.
    /// </summary>
    [SerializeField]
    private GameObject _selectedMark;

    [Foldout("Settings")]
    [SerializeField]
    private ELanguage _language = ELanguage.KOREAN;

    public ELanguage Language => _language;

    private void Awake()
    {
        _button.onClick.AddListener(HandleClicked);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(HandleClicked);
    }

    public void SetSelected(bool isSelected)
    {
        _selectedMark.SetActive(isSelected);
    }

    private void HandleClicked()
    {
        OnClicked?.Invoke(_language);
    }
}
