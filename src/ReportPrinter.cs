namespace SportEvents;

// Друк для табло в залі, ширина рядка 40 символів.
public class ReportPrinter
{
    public void PrintTable(string title, List<TableRow> rows)
    {
        Console.WriteLine("--- " + title + " ---");
        Console.WriteLine("Pos Team                   W   D   L   Goals  Pts");
        foreach (TableRow r in rows)
        {
            Console.WriteLine(FormatRow(r.Label, r.Name, r.Wins, r.Draws, r.Losses, r.ScoredFor, r.ScoredAgainst, r.Points));
        }
    }

    // podium for the awards ceremony, places 1-3
    public void PrintPodium(List<TableRow> rows)
    {
        foreach (TableRow r in rows)
        {
            if (r.Place < 1 || r.Place > 3)
                continue;
            string medal = r.Place == 1 ? "Gold" : r.Place == 2 ? "Silver" : "Bronze";
            Console.WriteLine(FormatRow(medal, r.Name, r.Wins, r.Draws, r.Losses, r.ScoredFor, r.ScoredAgainst, r.Points, 8));
        }
    }

    public static string FormatRow(
        string prefix,
        string name,
        int wins,
        int draws,
        int losses,
        int scoredFor,
        int scoredAgainst,
        int points,
        int prefixWidth = 4)
    {
        string line = prefix.PadRight(prefixWidth);
        line += name.PadRight(20);
        line += wins.ToString().PadLeft(4);
        line += draws.ToString().PadLeft(4);
        line += losses.ToString().PadLeft(4);
        line += (scoredFor + ":" + scoredAgainst).PadLeft(8);
        line += points.ToString().PadLeft(5);
        return line;
    }
}