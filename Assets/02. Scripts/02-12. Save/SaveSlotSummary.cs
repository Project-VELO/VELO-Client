/// <summary>
/// 타이틀 불러오기 창의 슬롯 한 칸에 적을 값입니다. 빈 칸과 읽지 못한 칸은 이름과 제목이 비어 있습니다.
/// </summary>
public class SaveSlotSummary
{
    public SaveSlotSummary(int slot, ESaveSlotState state, string userName, string storyTitle)
    {
        Slot = slot;
        State = state;
        UserName = userName;
        StoryTitle = storyTitle;
    }

    public int Slot { get; }
    public ESaveSlotState State { get; }
    public string UserName { get; }
    public string StoryTitle { get; }
}
