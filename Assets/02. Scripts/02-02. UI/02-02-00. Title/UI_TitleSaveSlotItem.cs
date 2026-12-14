using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VInspector;

/// <summary>
/// 불러오기 창의 슬롯 한 칸(T07)입니다. 번호, 유저명, 진행 중인 스토리 제목을 적고 누름을 알립니다.
/// 빈 칸은 그림처럼 글을 비우고, 읽지 못한 칸은 빈 칸으로 보이지 않게 상태 글을 적습니다(R17).
/// </summary>
public class UI_TitleSaveSlotItem : MonoBehaviour
{
    private const string BROKEN_LABEL = "불러오지 못함";

    public Action<SaveSlotSummary> OnClicked;

    [Foldout("Hierarchy")]
    [SerializeField]
    private Button _button;

    [SerializeField]
    private TMP_Text _numberText;

    [SerializeField]
    private TMP_Text _userNameText;

    [SerializeField]
    private TMP_Text _storyTitleText;

    /// <summary>
    /// 그림의 보라 띠입니다. 그림에서 사용 중인 칸에만 있어 사용 중일 때 켭니다(색은 기획자 입력).
    /// </summary>
    [SerializeField]
    private GameObject _usedMark;

    private SaveSlotSummary _summary;

    private void Awake()
    {
        _button.onClick.AddListener(HandleClicked);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(HandleClicked);
    }

    public void Refresh(SaveSlotSummary summary)
    {
        _summary = summary;

        _numberText.text = summary.Slot.ToString();
        _userNameText.text = summary.State == ESaveSlotState.BROKEN ? UiText.Localize(BROKEN_LABEL) : summary.UserName;
        _storyTitleText.text = summary.StoryTitle;
        _usedMark.SetActive(summary.State == ESaveSlotState.USED);
    }

    private void HandleClicked()
    {
        if (ReferenceEquals(_summary, null))
        {
            return;
        }

        OnClicked?.Invoke(_summary);
    }
}
