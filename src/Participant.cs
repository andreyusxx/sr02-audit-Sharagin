namespace SportEvents;

public class Participant
{
    public int Id { get; }
    public string Name { get; set; }
    public string City { get; set; }
    public string Division { get; set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
    public int ScoredFor { get; set; }
    public int ScoredAgainst { get; set; }
    public int Points { get; set; }
    public int PenaltyPoints { get; set; }
    public string Status { get; set; } = "OK";

    public int GoalDifference => ScoredFor - ScoredAgainst;

    public Participant(int id, string name, string city, string division)
    {
        Id = id;
        Name = name;
        City = city;
        Division = division;
    }
}