namespace SportEvents;

// Турнірна таблиця: очки, різниця м'ячів, перемоги.
// Повна рівність - спільне місце, за алфавітом (п. 7.3).
public class ResultTable
{
    private const int DefaultWinPoints = 3;
    private const string StatusDisqualified = "DQ";
    private const string StatusWithdrawn = "DNF";
    private static readonly DateTime PointsAnnulmentCutoff = new DateTime(2024, 8, 1);

    public static int RankCalls = 0;
    public List<string> Notes = new List<string>();   // для протоколу комітету
    private TournamentRepository repo;

    public ResultTable() : this(new TournamentRepository()) { }

    public ResultTable(TournamentRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        repo = repository;
    }

    public List<TableRow> Rank(List<Participant> teams, RankOptions options)
    {
        // TODO TD-01: замінити падіння NullReferenceException на ArgumentNullException.ThrowIfNull(teams); строк — до ЛР 7
        ArgumentNullException.ThrowIfNull(options);
        RankCalls++;
        Notes.Clear();

        var active = new List<Participant>();
        var dnf = new List<Participant>();
        var dq = new List<Participant>();
        GroupAndScoreParticipants(teams, options, active, dnf, dq);

        SortActiveTeams(active);
        var rows = BuildActiveRows(active);

        AppendOut(rows, dnf, StatusWithdrawn);
        if (options.ShowDisqualified)
            AppendOut(rows, dq, StatusDisqualified);

        EventLog.Write("table", "round " + options.Round + ": " + rows.Count + " rows");
        return rows;
    }

    public List<TableRow> Rank(List<Participant> teams, int winPoints, int round,
        bool showDisqualified)
    {
        return Rank(teams, new RankOptions
        {
            WinPoints = winPoints,
            Round = round,
            ShowDisqualified = showDisqualified
        });
    }

    public List<TableRow> Rank(List<Participant> teams)
    {
        return Rank(teams, new RankOptions());
    }

    public List<TableRow> RankDivision(string division, int round)
    {
        foreach (Match m in repo.Matches)
            if (m.Round == round && m.Status == MatchStatus.InProgress)
                return null;
        List<Participant> list = repo.ByDivision(division, true);
        if (list.Count == 0)
        {
            Console.WriteLine("No teams in division " + division);
            return null;
        }
        return Rank(list, new RankOptions { Round = round });
    }

    private void GroupAndScoreParticipants(
        List<Participant> teams,
        RankOptions options,
        List<Participant> active,
        List<Participant> dnf,
        List<Participant> dq)
    {
        foreach (var p in teams)
        {
            p.Points = p.Wins * options.WinPoints + p.Draws - p.PenaltyPoints;
            if (p.Status == StatusDisqualified)
            {
                Console.WriteLine("  (" + p.Name + " is disqualified, no place)");
                dq.Add(p);
            }
            else if (p.Status == StatusWithdrawn)
            {
                HandleWithdrawnPoints(p, options.TodayProvider);
                Notes.Add(p.Name + " withdrew");
                dnf.Add(p);
            }
            else
            {
                active.Add(p);
            }
        }
    }

    private void HandleWithdrawnPoints(Participant p, Func<DateTime> todayProvider)
    {
        if (todayProvider() >= PointsAnnulmentCutoff)
            return;

        if (p.Points != 0)
            Notes.Add(p.Name + ": " + p.Points + " pts annulled");
        p.Points = 0;
    }

    private static void SortActiveTeams(List<Participant> active)
    {
        for (int i = 0; i < active.Count - 1; i++)
        {
            for (int j = 0; j < active.Count - 1 - i; j++)
            {
                if (IsStrictlyBetter(active[j + 1], active[j]))
                {
                    (active[j], active[j + 1]) = (active[j + 1], active[j]);
                }
            }
        }
    }

    private static bool IsStrictlyBetter(Participant candidate, Participant current)
    {
        // TODO TD-02: додати 4-й рівень порівняння за алфавітом (п. 7.3) після узгодження з регламентом; строк — до ЛР 7
        bool hasMorePoints = candidate.Points > current.Points;
        bool hasBetterGoalDiff = candidate.Points == current.Points
            && candidate.GoalDifference > current.GoalDifference;
        bool hasMoreWins = candidate.Points == current.Points
            && candidate.GoalDifference == current.GoalDifference
            && candidate.Wins > current.Wins;

        return hasMorePoints || hasBetterGoalDiff || hasMoreWins;
    }

    private static List<TableRow> BuildActiveRows(List<Participant> active)
    {
        // TODO TD-03: замінити place++ на place = i + 1 після поділу позиції; строк — до ЛР 7
        var rows = new List<TableRow>();
        int place = 0;
        for (int i = 0; i < active.Count; i++)
        {
            Participant current = active[i];
            if (i == 0 || IsStrictlyBetter(active[i - 1], current))
                place++;

            rows.Add(CreateTableRow(current, place, place.ToString()));
        }
        return rows;
    }

    private static void AppendOut(List<TableRow> rows, List<Participant> list, string label)
    {
        foreach (var p in list)
            rows.Add(CreateTableRow(p, 0, label));
    }

    private static TableRow CreateTableRow(Participant p, int place, string label)
    {
        return new TableRow
        {
            Name = p.Name,
            Wins = p.Wins,
            Draws = p.Draws,
            Losses = p.Losses,
            ScoredFor = p.ScoredFor,
            ScoredAgainst = p.ScoredAgainst,
            Points = p.Points,
            Place = place,
            Label = label
        };
    }
}

public class RankOptions
{
    public int WinPoints { get; init; } = 3;
    public int Round { get; init; } = 0;
    public bool ShowDisqualified { get; init; } = true;
    public Func<DateTime> TodayProvider { get; init; } = () => DateTime.Today;
}

public class TableRow
{
    public int Place;
    public string Label;
    public string Name;
    public int Wins, Draws, Losses;
    public int ScoredFor, ScoredAgainst;
    public int Points;
}