namespace HRM.Assignment.Racing.Domain.Results;

/// <summary>
/// Bảng điểm quy đổi từ thứ tự về đích trong 1 VÒNG ĐUA (không phải cả cuộc đua - xem
/// <see cref="RaceRoundResult"/>). Điểm các vòng được cộng dồn theo từng lượt đăng ký để
/// suy ra hạng của cả cuộc đua; bảng xếp hạng giải đấu (TournamentStanding) vẫn dùng công
/// thức điểm riêng dựa trên hạng cuộc đua (không đổi - xem ResultQueries.PointsFor).
/// </summary>
public static class RoundPoints
{
    public static int For(int finishPosition) => finishPosition switch
    {
        1 => 100,
        2 => 50,
        3 => 25,
        4 => 15,
        5 => 10,
        _ => 0,
    };
}
