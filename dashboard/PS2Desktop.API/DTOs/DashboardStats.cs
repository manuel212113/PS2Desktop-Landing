namespace PS2Desktop.API.DTOs;

public class DashboardStats
{
    public int TotalGames { get; set; }
    public int TotalThemes { get; set; }
    public int TotalUsers { get; set; }
    public int TotalVotes { get; set; }
    public double AverageRating { get; set; }
}

public class VoteRequest
{
    public Guid ItemId { get; set; }
    public string ItemType { get; set; } = string.Empty;
    public int Value { get; set; }
}

public class FavoriteRequest
{
    public Guid ItemId { get; set; }
    public string ItemType { get; set; } = string.Empty;
}
