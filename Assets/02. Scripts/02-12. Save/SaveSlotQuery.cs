using System.Collections.Generic;

/// <summary>
/// 타이틀에서 슬롯들의 요약을 읽습니다. 파일을 읽기만 하고 새 게임을 만들거나 저장하지 않습니다.
/// PlayerDataProvider.Data에 닿으면 세이브가 없을 때 1번 슬롯이 저절로 만들어지기 때문입니다.
/// </summary>
public static class SaveSlotQuery
{
    private const string STORY_TITLE_FORMAT = "{0}-{1}. {2}";

    public static List<SaveSlotSummary> ReadAll(int slotCount)
    {
        MasterDataProvider.Instance.Build();

        List<SaveSlotSummary> summaries = new List<SaveSlotSummary>(slotCount);

        for (int slot = SavePaths.FIRST_SLOT; slot < SavePaths.FIRST_SLOT + slotCount; slot++)
        {
            summaries.Add(ReadSlot(slot));
        }

        return summaries;
    }

    /// <summary>
    /// 파일이 없는 첫 칸을 찾습니다. 읽지 못한 칸은 빈 칸이 아니라 건너뜁니다(덮어쓰지 않음).
    /// </summary>
    public static bool TryFindEmptySlot(int slotCount, out int emptySlot)
    {
        SaveService saveService = PlayerDataProvider.Instance.SaveService;

        for (int slot = SavePaths.FIRST_SLOT; slot < SavePaths.FIRST_SLOT + slotCount; slot++)
        {
            if (saveService.TryLoadSlot(slot, out _) == ESaveSlotState.EMPTY)
            {
                emptySlot = slot;
                return true;
            }
        }

        emptySlot = 0;
        return false;
    }

    private static SaveSlotSummary ReadSlot(int slot)
    {
        ESaveSlotState state = PlayerDataProvider.Instance.SaveService.TryLoadSlot(slot, out PlayerData data);

        if (state != ESaveSlotState.USED)
        {
            return new SaveSlotSummary(slot, state, string.Empty, string.Empty);
        }

        return new SaveSlotSummary(slot, state, GetUserName(data), GetStoryTitle(data));
    }

    /// <summary>
    /// 홈 프로필의 프로듀서 이름입니다. 정하지 않았으면 홈과 같은 기본 문구를 지금 언어로 씁니다.
    /// </summary>
    private static string GetUserName(PlayerData data)
    {
        string producerName = data.HomeProfile.ProducerName;
        return string.IsNullOrEmpty(producerName) ? UiText.Localize(HomeProfileService.DEFAULT_PRODUCER_NAME) : producerName;
    }

    /// <summary>
    /// 홈 스토리 카드가 가리키는 회차를 "챕터 번호-회차 번호. 제목"으로 적습니다(검수 1 Q4 답).
    /// </summary>
    private static string GetStoryTitle(PlayerData data)
    {
        StoryData story = NextStoryFinder.Find(data.Progress);

        if (ReferenceEquals(story, null))
        {
            return string.Empty;
        }

        return string.Format(STORY_TITLE_FORMAT, story.ChapterOrder, story.EpisodeNumber, story.Title);
    }
}
