using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VInspector;

/// <summary>
/// 타이틀의 불러오기 창(T03, T06, T07)입니다. 열 때마다 슬롯 파일을 다시 읽어 칸을 채우고,
/// 칸 누름은 타이틀 화면에 넘깁니다. 뒤로가기(T06)는 UI_Popup의 닫기 버튼입니다.
/// </summary>
public class UI_TitleSaveSlotPopup : UI_Popup
{
    public Action<SaveSlotSummary> OnSlotSelected;

    /// <summary>
    /// 프리팹에 미리 놓은 칸입니다. 칸 수가 곧 슬롯 상한입니다(검수 1 Q2 답: 그림대로 3칸).
    /// </summary>
    [Foldout("Hierarchy")]
    [SerializeField]
    private List<UI_TitleSaveSlotItem> _items = new List<UI_TitleSaveSlotItem>();

    public int SlotCount => _items.Count;

    protected override void Awake()
    {
        base.Awake();

        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].OnClicked += HandleSlotClicked;
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].OnClicked -= HandleSlotClicked;
        }
    }

    public override async UniTask OpenAsync()
    {
        RefreshSlots();
        await base.OpenAsync();
    }

    private void RefreshSlots()
    {
        List<SaveSlotSummary> summaries = SaveSlotQuery.ReadAll(_items.Count);

        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].Refresh(summaries[i]);
        }
    }

    private void HandleSlotClicked(SaveSlotSummary summary)
    {
        OnSlotSelected?.Invoke(summary);
    }
}
