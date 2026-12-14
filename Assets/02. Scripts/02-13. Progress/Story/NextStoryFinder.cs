using System.Collections.Generic;

/// <summary>
/// 이어서 볼 회차를 찾습니다. 홈 스토리 카드와 타이틀 슬롯 칸이 같은 회차를 가리키도록 한곳에 둡니다.
/// 목록 순서가 곧 진행 순서라 앞에서부터 훑습니다(기획서 3-F-3-1).
/// </summary>
public static class NextStoryFinder
{
    /// <summary>
    /// 아직 완료하지 않은 첫 회차를, 전부 완료했다면 마지막 회차를 돌려줍니다. 스토리가 없으면 null입니다.
    /// </summary>
    public static StoryData Find(GameProgressData progress)
    {
        List<StoryData> stories = MasterDataQuery.GetAllStoriesInDisplayOrder();

        if (stories.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < stories.Count; i++)
        {
            IStoryProgress storyProgress = progress.GetStoryProgress(stories[i].StoryId);

            if (ReferenceEquals(storyProgress, null) || !storyProgress.IsCompleted)
            {
                return stories[i];
            }
        }

        return stories[stories.Count - 1];
    }
}
