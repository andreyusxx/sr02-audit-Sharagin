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
        repo = repository;
    }

    // winPoints: 3 з сезону 2019/20, архівні таблиці - по 2.
    // DNF - після всіх без місця; DQ - в самому низу.
    public List<TableRow> Rank(List<Participant> teams, int winPoints, int round,
        bool showDisqualified)
    {
        RankCalls++;
        Notes.Clear();
        var rows = new List<TableRow>();
        var active = new List<Participant>();
        var dnf = new List<Participant>();
        var dq = new List<Participant>();
        foreach (var p in teams)
        {
            p.Points = p.Wins * winPoints + p.Draws - p.PenaltyPoints;
            if (p.Status == StatusDisqualified)
            {
                Console.WriteLine("  (" + p.Name + " is disqualified, no place)");
                dq.Add(p);
            }
            else if (p.Status == StatusWithdrawn)
            {
                if (DateTime.Today < PointsAnnulmentCutoff)
                {
                    if (p.Points != 0)
                        Notes.Add(p.Name + ": " + p.Points + " pts annulled");
                    p.Points = 0;
                }
                Notes.Add(p.Name + " withdrew");
                dnf.Add(p);
            }
            else
                active.Add(p);
        }

        //active.Sort((x, y) => y.Points.CompareTo(x.Points));
        for (int i = 0; i < active.Count - 1; i++)
        {
            for (int j = 0; j < active.Count - 1 - i; j++)
            {
                Participant a = active[j];
                Participant b = active[j + 1];
                int goalDiffA = a.ScoredFor - a.ScoredAgainst;
                int goalDiffB = b.ScoredFor - b.ScoredAgainst;
                bool hasMorePoints = b.Points > a.Points;
                bool hasBetterGoalDiff = b.Points == a.Points && goalDiffB > goalDiffA;
                bool hasMoreWins = b.Points == a.Points && goalDiffB == goalDiffA && b.Wins > a.Wins;
                if (hasMorePoints || hasBetterGoalDiff || hasMoreWins)
                {
                    active[j] = b;
                    active[j + 1] = a;
                }
            }
        }

        int place = 0;
        for (int i = 0; i < active.Count; i++)
        {
            Participant p = active[i];
            Participant up = active[Math.Max(0, i - 1)];
            int goalDiffUp = up.ScoredFor - up.ScoredAgainst;
            int goalDiffCurrent = p.ScoredFor - p.ScoredAgainst;
            bool upHasMorePoints = up.Points > p.Points;
            bool upHasBetterGoalDiff = up.Points == p.Points && goalDiffUp > goalDiffCurrent;
            bool upHasMoreWins = up.Points == p.Points && goalDiffUp == goalDiffCurrent && up.Wins > p.Wins;
            if (i == 0 || upHasMorePoints || upHasBetterGoalDiff || upHasMoreWins)
            {
                place++;
            }
            var row = new TableRow();
            row.Name = p.Name;
            row.Wins = p.Wins;
            row.Draws = p.Draws;
            row.Losses = p.Losses;
            row.ScoredFor = p.ScoredFor;
            row.ScoredAgainst = p.ScoredAgainst;
            row.Points = p.Points;
            row.Place = place;
            row.Label = place.ToString();
            rows.Add(row);
        }

        AppendOut(rows, dnf, StatusWithdrawn);
        if (showDisqualified)
            AppendOut(rows, dq, StatusDisqualified);
        EventLog.Write("table", "round " + round + ": " + rows.Count + " rows");
        return rows;
    }

    public List<TableRow> Rank(List<Participant> teams)
    {
        return Rank(teams, DefaultWinPoints, 0, true);
    }

    private void AppendOut(List<TableRow> rows, List<Participant> list, string label)
    {
        foreach (var p in list)
        {
            var row = new TableRow();
            row.Name = p.Name;
            row.Wins = p.Wins;
            row.Draws = p.Draws;
            row.Losses = p.Losses;
            row.ScoredFor = p.ScoredFor;
            row.ScoredAgainst = p.ScoredAgainst;
            row.Points = p.Points;
            row.Place = 0;
            row.Label = label;
            rows.Add(row);
        }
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
        return Rank(list, DefaultWinPoints, round, true);
    }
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