/// <summary>
/// 세이브 슬롯 한 칸의 상태입니다. 읽지 못한 칸(BROKEN)을 빈 칸과 나눠 덮어쓰지 않게 합니다.
/// </summary>
public enum ESaveSlotState
{
    EMPTY,
    USED,
    BROKEN
}
