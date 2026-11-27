namespace SportEvents;

public class Participant
{
    public int Id;
    public string Name;
    public string City;
    public string Division;
    public int Wins, Draws, Losses;
    public int ScoredFor, ScoredAgainst;
    public int Points;
    public int PenaltyPoints;
    public string Status = "OK";

    public int GoalDifference => ScoredFor - ScoredAgainst;

    public Participant(int id, string name, string city, string division)
    {
        Id = id;
        Name = name;
        City = city;
        Division = division;
    }
}