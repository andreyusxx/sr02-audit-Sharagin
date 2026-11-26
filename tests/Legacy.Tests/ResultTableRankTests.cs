using SportEvents;
using Xunit;

namespace Legacy.Tests;

public class ResultTableRankTests
{
    private static Participant CreateTeam(
        int id,
        string name,
        int wins,
        int draws,
        int losses,
        int scoredFor,
        int scoredAgainst,
        string status = "OK",
        int penaltyPoints = 0)
    {
        return new Participant(id, name, "Kyiv", "A")
        {
            Wins = wins,
            Draws = draws,
            Losses = losses,
            ScoredFor = scoredFor,
            ScoredAgainst = scoredAgainst,
            Status = status,
            PenaltyPoints = penaltyPoints
        };
    }

    [Fact]
    public void Rank_OrdersTeamsByPointsGoalDifferenceAndWins()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Team Wins", 5, 0, 2, 14, 10),      // 15 pts, GD +4, 5W
            CreateTeam(2, "Team Draws", 4, 3, 0, 14, 10),     // 15 pts, GD +4, 4W
            CreateTeam(3, "Team HighGD", 4, 3, 0, 18, 10),    // 15 pts, GD +8
            CreateTeam(4, "Team Leader", 6, 0, 1, 15, 8)      // 18 pts
        };

        var rows = table.Rank(teams, 3, 10, true);

        Assert.Equal(4, rows.Count);
        Assert.Equal("Team Leader", rows[0].Name);
        Assert.Equal(1, rows[0].Place);
        Assert.Equal("Team HighGD", rows[1].Name);
        Assert.Equal(2, rows[1].Place);
        Assert.Equal("Team Wins", rows[2].Name);
        Assert.Equal(3, rows[2].Place);
        Assert.Equal("Team Draws", rows[3].Name);
        Assert.Equal(4, rows[3].Place);
    }

    [Fact]
    public void Rank_AppliesPenaltyPointsCorrectly()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Penalized", 4, 0, 0, 10, 2, penaltyPoints: 4), // 12 - 4 = 8 pts
            CreateTeam(2, "Clean", 3, 0, 1, 8, 4, penaltyPoints: 0)       // 9 pts
        };

        var rows = table.Rank(teams, 3, 5, true);

        Assert.Equal("Clean", rows[0].Name);
        Assert.Equal(9, rows[0].Points);
        Assert.Equal("Penalized", rows[1].Name);
        Assert.Equal(8, rows[1].Points);
    }

    [Fact]
    public void Rank_SupportsArchiveTwoPointsPerWinSystem()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "ManyWins", 4, 0, 2, 10, 8),  // 4*2 + 0 = 8 pts
            CreateTeam(2, "ManyDraws", 2, 5, 0, 9, 7)   // 2*2 + 5 = 9 pts
        };

        var rows = table.Rank(teams, 2, 7, true);

        Assert.Equal("ManyDraws", rows[0].Name);
        Assert.Equal(9, rows[0].Points);
        Assert.Equal("ManyWins", rows[1].Name);
        Assert.Equal(8, rows[1].Points);
    }

    [Fact]
    public void Rank_PlacesDnfAfterActiveAndDqAtBottomWhenShown()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Disqualified", 5, 0, 0, 20, 2, status: "DQ"),
            CreateTeam(2, "Withdrawn", 4, 0, 1, 12, 5, status: "DNF"),
            CreateTeam(3, "Active", 1, 0, 4, 4, 12, status: "OK")
        };

        var rows = table.Rank(teams, 3, 8, showDisqualified: true);

        Assert.Equal(3, rows.Count);
        Assert.Equal("Active", rows[0].Name);
        Assert.Equal("1", rows[0].Label);
        Assert.Equal("Withdrawn", rows[1].Name);
        Assert.Equal(0, rows[1].Place);
        Assert.Equal("DNF", rows[1].Label);
        Assert.Contains("Withdrawn withdrew", table.Notes);
        Assert.Equal("Disqualified", rows[2].Name);
        Assert.Equal(0, rows[2].Place);
        Assert.Equal("DQ", rows[2].Label);
    }

    [Fact]
    public void Rank_HidesDisqualifiedTeamsWhenFlagIsFalse()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Disqualified", 5, 0, 0, 20, 2, status: "DQ"),
            CreateTeam(2, "Active", 2, 1, 1, 7, 5, status: "OK")
        };

        var rows = table.Rank(teams, 3, 4, showDisqualified: false);

        Assert.Single(rows);
        Assert.Equal("Active", rows[0].Name);
    }

    [Fact]
    public void Rank_EmptyList_ReturnsEmptyTable()
    {
        var table = new ResultTable();

        var rows = table.Rank(new List<Participant>(), 3, 1, true);

        Assert.Empty(rows);
    }

    [Fact]
    public void Rank_NullList_ThrowsNullReferenceException_Def06()
    {
        var table = new ResultTable();

        // Фіксація поточної поведінки до рефакторингу (DEF-06)
        Assert.Throws<NullReferenceException>(() => table.Rank(null!, 3, 1, true));
    }

    [Fact]
    public void Rank_DefaultOverload_UsesThreeWinPointsAndShowsDq()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Active", 2, 0, 0, 5, 1),
            CreateTeam(2, "Disqualified", 1, 0, 0, 3, 0, status: "DQ")
        };

        var rows = table.Rank(teams);

        Assert.Equal(2, rows.Count);
        Assert.Equal(6, rows[0].Points);
        Assert.Equal("DQ", rows[1].Label);
    }

    [Fact]
    public void Rank_EqualTeams_SharesPlaceAndAssignsSequentialNextPlace_Def03()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Alpha", 3, 1, 1, 10, 5), // 10 pts
            CreateTeam(2, "Beta", 3, 1, 1, 10, 5),  // 10 pts
            CreateTeam(3, "Gamma", 1, 0, 4, 4, 12)  // 3 pts
        };

        var rows = table.Rank(teams, 3, 5, true);

        Assert.Equal(1, rows[0].Place);
        Assert.Equal(1, rows[1].Place);
        // Поточна успадкована поведінка (DEF-03): присвоює місце 2 замість 3
        Assert.Equal(2, rows[2].Place);
    }

    [Fact]
    public void Rank_EqualTeams_PreservesInputOrderWithoutAlphabeticalSort_Def02()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Zeta", 2, 1, 1, 8, 6),
            CreateTeam(2, "Alpha", 2, 1, 1, 8, 6)
        };

        var rows = table.Rank(teams, 3, 4, true);

        // Поточна успадкована поведінка (DEF-02): не сортує за алфавітом при повній рівності
        Assert.Equal("Zeta", rows[0].Name);
        Assert.Equal("Alpha", rows[1].Name);
    }

    [Fact]
    public void Rank_CurrentYear2026_DoesNotAnnulDnfPoints_Def04()
    {
        var table = new ResultTable();
        var teams = new List<Participant>
        {
            CreateTeam(1, "Withdrawn", 3, 1, 0, 9, 3, status: "DNF") // 10 pts
        };

        var rows = table.Rank(teams, 3, 5, true);

        Assert.Equal(10, rows[0].Points);
        Assert.DoesNotContain(table.Notes, n => n.Contains("annulled"));
    }
}