using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

/// <summary>
/// Exports: a CSV file that opens in Excel, and a plain-text summary report.
/// Files are saved in the "exports" folder next to the program.
/// </summary>
public class ReportService
{
    private const string ExportFolder = "exports";

    // ------------------------------------------------------------ Task 4
    /// <summary>
    /// Makes one value safe for a CSV cell.
    /// </summary>
    public static string EscapeCsv(string value)
    {
        if (value == null)
            return "";

        if (value.Contains("\""))
            value = value.Replace("\"", "\"\"");

        if (value.Contains(",") || value.Contains("\"") ||
            value.Contains("\n") || value.Contains("\r"))
            value = "\"" + value + "\"";

        return value;
    }

    /// <summary>
    /// Writes every player to a CSV file and returns the file's path.
    /// </summary>
    public string ExportPlayersCsv(List<Player> players)
    {
        List<string> lines = new List<string>();
        lines.Add("Rank,Tag,Name,Tier,Points,Wins,Matches,Hours,Last match");

        foreach (Player player in players)
        {
            string line =
                player.Rank + "," +
                EscapeCsv(player.Tag) + "," +
                EscapeCsv(player.Name) + "," +
                EscapeCsv(player.Tier) + "," +
                player.Points + "," +
                player.Wins + "," +
                player.Matches + "," +
                player.HoursPlayed.ToString("0.0", CultureInfo.InvariantCulture) + "," +
                EscapeCsv(player.LastMatch.HasValue
                    ? player.LastMatch.Value.ToString("yyyy-MM-dd")
                    : "");

            lines.Add(line);
        }

        return WriteFile("players_", ".csv", lines);
    }

    // ------------------------------------------------------------ Given
    public string ExportSummaryTxt(PlayerManager manager, User user)
    {
        List<Player> board = manager.GetSorted("Leaderboard (points)");
        List<string> lines = new List<string>();
        lines.Add("SKY RUNNER CUP - SUMMARY REPORT");
        lines.Add("Created:    " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        lines.Add("Created by: " + user.DisplayName + " (" + user.Role + ")");
        lines.Add("");
        lines.Add("Total players: " + manager.Count);
        foreach (string tier in Player.TierOrder)
            lines.Add("  " + tier.PadRight(10) + manager.FilterByTier(tier).Count);
        lines.Add("");
        lines.Add("Top 3 on the leaderboard:");
        for (int i = 0; i < Math.Min(3, board.Count); i++)
            lines.Add("  " + board[i].Rank + ". " + board[i].Name + " (" + board[i].Points + " points)");
        lines.Add("");
        lines.Add("Top 3 most active players:");
        List<Player> active = manager.GetSorted("Most active (hours)");
        for (int i = 0; i < Math.Min(3, active.Count); i++)
            lines.Add("  " + active[i].Name + " (" + active[i].HoursPlayed.ToString("0.0", CultureInfo.InvariantCulture) +
                      " hours)");
        return WriteFile("summary_", ".txt", lines);
    }

    private string WriteFile(string prefix, string extension, List<string> lines)
    {
        Directory.CreateDirectory(ExportFolder);
        string path = Path.Combine(ExportFolder, prefix + DateTime.Now.ToString("yyyyMMdd_HHmmss") + extension);
        // UTF-8 with a byte order mark, so Excel shows every character correctly
        File.WriteAllLines(path, lines, new UTF8Encoding(true));
        Logger.GetInstance().Log("Exported " + path);
        return path;
    }
}
