using UnityEngine;
using VInspector;

public class UI_Live : MonoBehaviour
{
    [Foldout("Hierarchy")]
    [Header("Sub UI Panels")]
    [SerializeField]
    private UI_LiveScorePanel _scorePanel;

    [SerializeField]
    private UI_LiveComboPanel _comboPanel;

    [SerializeField]
    private UI_LiveHitPanel _judgementPanel;

    [SerializeField]
    private UI_LiveTrackLanes _noteLanes;

    [SerializeField]
    private UI_LiveCountdownPanel _countdownPanel;

    [Tooltip("레인 하단 판정 링의 연출입니다. 판정에는 관여하지 않지만 링은 상시 표시되는 아트이므로, 비워 두면 트랙 아래가 비어 보입니다.")]
    [SerializeField]
    private UI_LiveLaneFeedback _laneFeedback;

    [Tooltip("판정이 확정될 때 판정선 자리에 띄우는 타격 이펙트입니다. PERFECT만 크게, GREAT와 GOOD은 작게 띄우고 BAD는 띄우지 않습니다.")]
    [SerializeField]
    private UI_LiveHitEffect _hitEffect;

    private LiveJudgementProcessor _judgementProcessor;

    public UI_LiveScorePanel ScorePanel => _scorePanel;
    public UI_LiveComboPanel ComboPanel => _comboPanel;
    public UI_LiveHitPanel JudgementPanel => _judgementPanel;
    public UI_LiveTrackLanes NoteLanes => _noteLanes;
    public UI_LiveCountdownPanel CountdownPanel => _countdownPanel;
    public UI_LiveLaneFeedback LaneFeedback => _laneFeedback;

    /// <summary>
    /// 타격 이펙트는 레인 모양을 트랙에서 받아야 하는데 트랙은 다른 프리팹이라, 씬에서 이어 둔 레인 참조를 여기서 넘깁니다.
    /// </summary>
    private void Awake()
    {
        _hitEffect.Init(_noteLanes);
    }

    private void OnDestroy()
    {
        if (_judgementProcessor == null)
        {
            return;
        }

        _judgementProcessor.OnNoteJudged -= RefreshJudgement;
        _judgementProcessor.OnScoreChanged -= RefreshScoreHud;
        _judgementProcessor.OnSessionReset -= ResetHud;
    }

    /// <summary>
    /// 판정기의 통지를 받아 점수·콤보·판정 표시를 갱신합니다. 판정기가 UI를 직접 참조하는 대신
    /// 화면이 도메인을 관찰하는 방향이라, 씬을 여는 컨트롤러가 이 메서드로 배선을 맡깁니다.
    /// </summary>
    public void BindJudgement(LiveJudgementProcessor judgementProcessor)
    {
        _judgementProcessor = judgementProcessor;

        judgementProcessor.OnNoteJudged += RefreshJudgement;
        judgementProcessor.OnScoreChanged += RefreshScoreHud;
        judgementProcessor.OnSessionReset += ResetHud;
    }

    /// <summary>
    /// 레인 키가 눌린 순간의 표시입니다. 판정과 상관없이 켜므로, 칠 노트가 없는 레인을 눌러도 입력이 들어갔음을 알 수 있습니다.
    /// </summary>
    public void RefreshLanePress(int lane)
    {
        _hitEffect.RefreshLaneFlash(lane);

        if (_laneFeedback != null)
        {
            _laneFeedback.RefreshLanePress(lane);
        }
    }

    /// <summary>
    /// 플레이 중에만 필요한 표시(점수·콤보·판정)를 한꺼번에 켜고 끕니다.
    /// 채보 에디터는 같은 UI를 얹어 두고 테스트 플레이 동안에만 보여 주므로, 묶어서 다루는 창구가 필요합니다.
    /// 리듬게임 씬은 항상 켜져 있으면 되므로 이 메서드를 쓰지 않습니다.
    /// </summary>
    public void SetPlayHudVisible(bool isVisible)
    {
        SetActive(_scorePanel, isVisible);
        SetActive(_comboPanel, isVisible);
        SetActive(_judgementPanel, isVisible);
    }

    private static void SetActive(MonoBehaviour panel, bool isVisible)
    {
        if (panel == null)
        {
            return;
        }

        panel.gameObject.SetActive(isVisible);
    }

    private void RefreshJudgement(LiveNoteJudgement result)
    {
        _judgementPanel.RefreshJudgement(result.Judgement);
        _hitEffect.RefreshHitEffect(result.Note.Lane, result.Judgement);
    }

    private void RefreshScoreHud()
    {
        LiveScoreTracker tracker = _judgementProcessor.ScoreTracker;
        int totalNoteCount = _judgementProcessor.TotalNoteCount;

        _scorePanel.SetScore(tracker.Score);
        _comboPanel.SetCombo(tracker.Combo);

        // 결과 화면과 같은 분모(전체 노트 수)를 씁니다. 이미 판정된 노트만 분모로 삼으면 첫 PERFECT에 막대가 가득 차서,
        // 플레이 중에 보이는 등급이 최종 등급과 어긋납니다.
        float accuracy = LiveRankEvaluator.GetAccuracy(tracker.Score, totalNoteCount);
        _scorePanel.RefreshRankProgress(accuracy, LiveRankEvaluator.Evaluate(accuracy, tracker.PerfectCount, totalNoteCount));
    }

    private void ResetHud()
    {
        RefreshScoreHud();
        _judgementPanel.ClearJudgement();
        _hitEffect.ClearHitEffects();
    }
}
