namespace CompTracker.Data.Entities;

public enum ScoringType
{
    TimeLowest,   // speedrun: fastest time wins, value stored in milliseconds
    TimeHighest,  // longest time wins (survival, endurance), also stored in milliseconds
    ScoreHighest,
    ScoreLowest,
    Bracket,      // double elimination; places come from the bracket, stored as the place number (1 = champion)
    BracketSingle, // single elimination, otherwise the same as Bracket
}

public static class ScoringTypeExtensions
{
    public static string Label(this ScoringType type) => type switch
    {
        ScoringType.TimeLowest => "Speedrun (fastest time)",
        ScoringType.TimeHighest => "Longest time (longest wins)",
        ScoringType.ScoreHighest => "High score (highest wins)",
        ScoringType.ScoreLowest => "Low score (lowest wins)",
        ScoringType.Bracket => "Bracket (double elimination)",
        ScoringType.BracketSingle => "Bracket (single elimination)",
        _ => type.ToString(),
    };

    public static string ShortLabel(this ScoringType type) => type switch
    {
        ScoringType.TimeLowest => "Speedrun",
        ScoringType.TimeHighest => "Longest time",
        ScoringType.ScoreHighest => "High score",
        ScoringType.ScoreLowest => "Low score",
        ScoringType.Bracket => "Double elim",
        ScoringType.BracketSingle => "Single elim",
        _ => type.ToString(),
    };

    public static bool LowerIsBetter(this ScoringType type) => type is not (ScoringType.ScoreHighest or ScoringType.TimeHighest);

    // Scores entered and shown as a time (milliseconds), with the hr/min/sec/ms boxes.
    public static bool IsTime(this ScoringType type) => type is ScoringType.TimeLowest or ScoringType.TimeHighest;

    // Head-to-head games played as a bracket (either kind) rather than by posting scores.
    public static bool IsBracket(this ScoringType type) => type is ScoringType.Bracket or ScoringType.BracketSingle;
}

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public ScoringType ScoringType { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    // Tracked like any other game (standings, brackets, todo, ticker) but worth no points on the leaderboard.
    public bool ForFun { get; set; }

    // Bracket games only: the first-round slots as comma-separated player ids, 0 for a bye (see BracketEngine).
    public string? BracketSlots { get; set; }

    // Matchups are rearranged until the bracket is locked in; winners can only be picked after that.
    public bool BracketLocked { get; set; }

    public List<Score> Scores { get; set; } = [];
    public List<BracketResult> BracketResults { get; set; } = [];
}
