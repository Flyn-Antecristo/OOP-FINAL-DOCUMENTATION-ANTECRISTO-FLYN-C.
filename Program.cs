using System;
using System.IO;
using Spectre.Console;

class Question
{
    public string Prompt;
    public string[] Options;     // empty para if the player types the answer or fill in the blanks
    public string Answer;        // "B" for multiple choice, or ang typed word
    public string Hint;
    public string Explanation;
    public int Damage;
    public string Notes;         // extra study note (optional). If it is empty, Study Notes shows the Explanation instead.
    public string Topic;

    public Question(string prompt, string[] options, string answer,
                    string hint, string explanation, int damage, string notes = "", string topic = "")
    {
        Prompt = prompt;
        Options = options;
        Answer = answer;
        Hint = hint;
        Explanation = explanation;
        Damage = damage;
        Notes = notes;
        Topic = topic;
    }
}

class Boss
{
    public string Name;
    public string Art;           // ASCII art picture para sa boss
    public int Hp;
    public int MaxHp;
    public Question[] Questions;
    public string IntroTaunt;
    public string[] HitReactions;
    public string[] MockReactions;
    public string PlayerDeathTaunt;
    public string DefeatedReaction;

    private int hitCount = 0;
    private int mockCount = 0;
    private int lastHitIndex = -1;
    private int lastMockIndex = -1;

    public Boss(string name, string art, Question[] questions,
                string introTaunt,
                string[] hitReactions,
                string[] mockReactions,
                string playerDeathTaunt,
                string defeatedReaction)
    {
        Name = name;
        Art = art;
        Questions = questions;
        IntroTaunt = introTaunt;
        HitReactions = hitReactions;
        MockReactions = mockReactions;
        PlayerDeathTaunt = playerDeathTaunt;
        DefeatedReaction = defeatedReaction;

        // Boss HP = total damage of all its questions
        foreach (Question q in questions)
        {
            MaxHp = MaxHp + q.Damage;
        }
        Hp = MaxHp;
    }

    public string GetRandomHitReaction()
    {
        if (HitReactions.Length == 0) return "Grr... lucky guess!";
        if (HitReactions.Length == 1) return HitReactions[0];

        int chosenIndex;
        if (hitCount < HitReactions.Length)
        {
            chosenIndex = hitCount;
        }
        else
        {
            do
            {
                chosenIndex = Random.Shared.Next(HitReactions.Length);
            } while (chosenIndex == lastHitIndex);
        }

        hitCount++;
        lastHitIndex = chosenIndex;
        return HitReactions[chosenIndex];
    }

    public string GetRandomMockReaction()
    {
        if (MockReactions.Length == 0) return "Hahaha! Did you even study?!";
        if (MockReactions.Length == 1) return MockReactions[0];

        int chosenIndex;
        if (mockCount < MockReactions.Length)
        {
            chosenIndex = mockCount;
        }
        else
        {
            do
            {
                chosenIndex = Random.Shared.Next(MockReactions.Length);
            } while (chosenIndex == lastMockIndex);
        }

        mockCount++;
        lastMockIndex = chosenIndex;
        return MockReactions[chosenIndex];
    }
}

// holds the information that is written to / read from the save file
class SaveData
{
    public string PlayerName;
    public int Score;
    public int HintsLeft;
    public int RevivesLeft;
    public int BossesDefeated;
    public string Difficulty;
    public int QuestionIndex;
    public int PlayerHp;

    public SaveData(string playerName, int score, int hintsLeft, int revivesLeft, int bossesDefeated, string difficulty, int questionIndex = 0, int playerHp = 100)
    {
        PlayerName = playerName;
        Score = score;
        HintsLeft = hintsLeft;
        RevivesLeft = revivesLeft;
        BossesDefeated = bossesDefeated;
        Difficulty = difficulty;
        QuestionIndex = questionIndex;
        PlayerHp = playerHp;
    }
}

// all the file handling (System.IO) is in this one class
class FileManager
{
    private static readonly string FolderPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        "C# FILE HANDLINGSZ"
    );
    private static readonly string SaveFile = Path.Combine(FolderPath, "savegame.txt");
    private static readonly string LeaderboardFile = Path.Combine(FolderPath, "leaderboard.txt");
    private static readonly string FeedbackFile = Path.Combine(FolderPath, "feedback.txt");

    public static void EnsureLeaderboardExists()
    {
        if (File.Exists(LeaderboardFile)) return;

        try
        {
            Directory.CreateDirectory(FolderPath);
            string[] initialRecords = new string[]
            {
                "Juan,95,Sophomore,2022-05-14",
                "Miguel,59,Freshman,2023-02-09",
                "Jerome,139,Junior,2023-12-12",
                "Jasmine,29,Freshman,2023-12-20",
                "Cheska,160,Junior,2024-01-18",
                "Kenji,165,Junior,2024-02-27",
                "Trixie,133,Junior,2024-03-15",
                "Dennis,151,Junior,2024-05-06",
                "Nico,130,Junior,2024-06-21",
                "Juan,102,Sophomore,2024-08-12",
                "Kenji,97,Sophomore,2024-09-25",
                "Miguel,64,Freshman,2024-10-30",
                "Shane,128,Junior,2024-11-19",
                "Emman,137,Junior,2025-01-14",
                "Ivy,81,Sophomore,2025-02-10",
                "Rico,80,Sophomore,2025-02-26",
                "Jerome,192,Senior,2025-03-18",
                "Shane,118,Sophomore,2025-04-22",
                "Cheska,179,Senior,2025-06-09",
                "Maria,107,Sophomore,2025-07-15",
                "Bea,199,Senior,2025-08-20",
                "Jerome,112,Sophomore,2025-09-11",
                "Jasmine,198,Senior,2025-10-06",
                "Lara,163,Junior,2025-11-13",
                "Aira,121,Sophomore,2025-12-02",
                "Bea,106,Sophomore,2026-01-12",
                "Shane,182,Senior,2026-01-29",
                "Jasmine,192,Senior,2026-02-17",
                "Jared,196,Senior,2026-03-10",
                "Aira,193,Senior,2026-03-24",
                "Hannah,155,Junior,2026-04-15",
                "Kyla,198,Senior,2026-05-05",
                "Jasmine,110,Sophomore,2026-06-16",
                "Juan,186,Senior,2026-07-08",
                "Aira,109,Sophomore,2026-08-04",
                "Miguel,209,Senior,2026-08-26",
                "Carlo,159,Junior,2026-09-15",
                "Jasmine,196,Senior,2026-10-06",
                "Ivy,177,Senior,2026-10-22",
                "Rico,131,Junior,2026-11-09"
            };
            File.WriteAllLines(LeaderboardFile, initialRecords);
        }
        catch (Exception) { }
    }

    public static void SaveGame(SaveData data)
    {
        try
        {
            string[] lines = new string[]
            {
                "Name: " + data.PlayerName,
                "Score: " + data.Score,
                "Hints Left: " + data.HintsLeft,
                "Revives Left: " + data.RevivesLeft,
                "Bosses Defeated: " + data.BossesDefeated,
                "Difficulty: " + data.Difficulty,
                "Question Index: " + data.QuestionIndex,
                "Player HP: " + data.PlayerHp
            };
            Directory.CreateDirectory(FolderPath);
            File.WriteAllLines(SaveFile, lines);
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, the game could not be saved.");
        }
    }

    public static SaveData? LoadGame()
    {
        if (!File.Exists(SaveFile))
        {
            return null;
        }

        try
        {
            string[] lines = File.ReadAllLines(SaveFile);
            if (lines.Length < 5)
            {
                return null;
            }

            int score = 0;
            int hints = 0;
            int revives = 0;
            int defeated = 0;

            if (!int.TryParse(lines[1].Replace("Score: ", "").Trim(), out score)) return null;
            if (!int.TryParse(lines[2].Replace("Hints Left: ", "").Trim(), out hints)) return null;
            if (!int.TryParse(lines[3].Replace("Revives Left: ", "").Trim(), out revives)) return null;
            if (!int.TryParse(lines[4].Replace("Bosses Defeated: ", "").Trim(), out defeated)) return null;

            if (score < 0) return null;
            if (hints < 0 || hints > 3) return null;
            if (revives < 0 || revives > 3) return null;
            if (defeated < 0 || defeated > 3) return null;

            string name = lines[0].Replace("Name: ", "");
            if (name.Trim() == "")
            {
                name = "Teknoy";
            }

            string difficulty = "Normal";
            if (lines.Length >= 6)
            {
                string diff = lines[5].Replace("Difficulty: ", "").Trim();
                if (diff == "Easy" || diff == "Normal" || diff == "Hard")
                {
                    difficulty = diff;
                }
            }

            int questionIndex = 0;
            if (lines.Length >= 7)
            {
                if (!int.TryParse(lines[6].Replace("Question Index: ", "").Trim(), out questionIndex) || questionIndex < 0)
                    return null;
            }

            int savedHp = 100;
            if (lines.Length >= 8)
            {
                if (!int.TryParse(lines[7].Replace("Player HP: ", "").Trim(), out savedHp) || savedHp <= 0 || savedHp > 125)
                    return null;
            }

            return new SaveData(name, score, hints, revives, defeated, difficulty, questionIndex, savedHp);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public static void DeleteSave()
    {
        try
        {
            if (File.Exists(SaveFile))
            {
                File.Delete(SaveFile);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Could not delete the old save file.");
        }
    }

    public static void SaveScore(string name, int score, string rank)
    {
        try
        {
            string cleanName = name.Replace(",", " ");
            string today = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            Directory.CreateDirectory(FolderPath);
            File.AppendAllText(LeaderboardFile, cleanName + "," + score + "," + rank + "," + today + Environment.NewLine);
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, the score could not be saved to the leaderboard.");
        }
    }

    public static void PruneOldRecords()
    {
        if (!File.Exists(LeaderboardFile))
        {
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(LeaderboardFile);
            DateTime cutoff = DateTime.Today.AddYears(-3);
            string[] kept = new string[lines.Length];
            int keptCount = 0;
            bool removedAny = false;

            foreach (string line in lines)
            {
                if (line.Trim() == "")
                {
                    continue;
                }

                string[] parts = line.Split(',');
                DateTime date = DateTime.MinValue;
                bool hasDate = parts.Length == 4 && DateTime.TryParseExact(parts[3].Trim(), "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out date);

                if (hasDate && date < cutoff)
                {
                    removedAny = true;
                    continue;
                }

                kept[keptCount] = line;
                keptCount++;
            }

            if (removedAny)
            {
                string[] result = new string[keptCount];
                for (int i = 0; i < keptCount; i++)
                {
                    result[i] = kept[i];
                }
                File.WriteAllLines(LeaderboardFile, result);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Could not clean the old records.");
        }
    }

    public static void ShowLeaderboard()
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow bold]LEADERBOARD (TOP 5)[/]").RuleStyle("maroon"));
        Console.WriteLine();

        if (!File.Exists(LeaderboardFile))
        {
            Console.WriteLine("No scores yet. Be the first Teknoy on the board!");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(LeaderboardFile);
            string[] names = new string[lines.Length];
            int[] scores = new int[lines.Length];
            string[] ranks = new string[lines.Length];
            int count = 0;

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                int s = 0;
                if ((parts.Length == 3 || parts.Length == 4) && int.TryParse(parts[1], out s))
                {
                    names[count] = parts[0];
                    scores[count] = s;
                    ranks[count] = parts[2];
                    count++;
                }
            }

            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (scores[j] < scores[j + 1])
                    {
                        int tempScore = scores[j];
                        scores[j] = scores[j + 1];
                        scores[j + 1] = tempScore;

                        string tempName = names[j];
                        names[j] = names[j + 1];
                        names[j + 1] = tempName;

                        string tempRank = ranks[j];
                        ranks[j] = ranks[j + 1];
                        ranks[j + 1] = tempRank;
                    }
                }
            }

            if (count == 0)
            {
                Console.WriteLine("No scores yet. Be the first Teknoy on the board!");
                return;
            }

            var table = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(Color.Gold1));
            table.AddColumn("[yellow]#[/]");
            table.AddColumn("[yellow]Teknoy[/]");
            table.AddColumn(new TableColumn("[yellow]Score[/]").RightAligned());
            table.AddColumn("[yellow]Rank[/]");

            int top = Math.Min(5, count);
            for (int i = 0; i < top; i++)
            {
                table.AddRow(
                    (i + 1).ToString(),
                    Markup.Escape(names[i]),
                    "[gold1 bold]" + scores[i] + "[/]",
                    Markup.Escape(ranks[i])
                );
            }

            AnsiConsole.Write(table);
            ShowRankChart();
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, the leaderboard could not be read.");
        }
    }

    public static void ShowRankChart()
    {
        Console.WriteLine();
        if (!File.Exists(LeaderboardFile))
        {
            return;
        }

        try
        {
            DateTime cutoff = DateTime.Today.AddYears(-3);
            string[] lines = File.ReadAllLines(LeaderboardFile);

            int gradCount = 0;
            int seniorCount = 0;
            int juniorCount = 0;
            int sophCount = 0;
            int freshCount = 0;

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                DateTime entryDate = DateTime.MinValue;
                bool hasValidDate = parts.Length == 4 && DateTime.TryParseExact(parts[3].Trim(), "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out entryDate);

                if (parts.Length == 3 || (hasValidDate && entryDate >= cutoff))
                {
                    string rank = parts[2].Trim();
                    if (rank == "Teknoy Graduate") gradCount++;
                    else if (rank == "Senior") seniorCount++;
                    else if (rank == "Junior") juniorCount++;
                    else if (rank == "Sophomore") sophCount++;
                    else if (rank == "Freshman") freshCount++;
                }
            }

            var chart = new BarChart()
                .Width(58)
                .Label("[yellow bold]TEKNOY RANK DISTRIBUTION (LAST 3 YEARS)[/]")
                .CenterLabel();

            chart.AddItem("Teknoy Graduate", gradCount, Color.Gold1);
            chart.AddItem("Senior", seniorCount, Color.Maroon);
            chart.AddItem("Junior", juniorCount, Color.Orange1);
            chart.AddItem("Sophomore", sophCount, Color.Yellow);
            chart.AddItem("Freshman", freshCount, Color.Red);

            AnsiConsole.Write(new Panel(chart).Border(BoxBorder.Rounded).BorderStyle(new Style(Color.Maroon)));
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, the rank chart could not be displayed.");
        }
    }

    public static void ShowRecords()
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow bold]RECORDS: LAST 3 YEARS[/]").RuleStyle("maroon"));
        Console.WriteLine();

        if (!File.Exists(LeaderboardFile))
        {
            Console.WriteLine("No records yet. Finish a game to add the first one!");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(LeaderboardFile);
            DateTime cutoff = DateTime.Today.AddYears(-3);
            int firstYear = cutoff.Year;
            int yearCount = DateTime.Today.Year - firstYear + 1;

            int[] games = new int[yearCount];
            int[] totals = new int[yearCount];
            int[] best = new int[yearCount];
            string[] bestName = new string[yearCount];

            string[] names = new string[lines.Length];
            int[] scores = new int[lines.Length];
            string[] ranks = new string[lines.Length];
            DateTime[] dates = new DateTime[lines.Length];
            int count = 0;
            int undated = 0;

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                int s = 0;
                DateTime d = DateTime.MinValue;

                if (parts.Length == 3)
                {
                    undated++;
                }
                else if (parts.Length == 4 && int.TryParse(parts[1], out s)
                         && DateTime.TryParseExact(parts[3].Trim(), "yyyy-MM-dd",
                            System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d))
                {
                    int slot = d.Year - firstYear;
                    if (d >= cutoff && slot >= 0 && slot < yearCount)
                    {
                        names[count] = parts[0];
                        scores[count] = s;
                        ranks[count] = parts[2];
                        dates[count] = d;
                        count++;

                        games[slot]++;
                        totals[slot] = totals[slot] + s;
                        if (s > best[slot])
                        {
                            best[slot] = s;
                            bestName[slot] = parts[0];
                        }
                    }
                }
            }

            if (count == 0)
            {
                Console.WriteLine("No records in the last 3 years.");
                return;
            }

            AnsiConsole.MarkupLine("[dim]Showing records from " + cutoff.ToString("yyyy-MM-dd") + " until today.[/]\n");

            var yearTable = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(Color.Gold1));
            yearTable.AddColumn("[yellow]Year[/]");
            yearTable.AddColumn(new TableColumn("[yellow]Games[/]").RightAligned());
            yearTable.AddColumn(new TableColumn("[yellow]Average[/]").RightAligned());
            yearTable.AddColumn("[yellow]Best Score[/]");

            for (int y = yearCount - 1; y >= 0; y--)
            {
                int year = firstYear + y;
                if (games[y] == 0)
                {
                    yearTable.AddRow(year.ToString(), "0", "-", "-");
                }
                else
                {
                    int average = totals[y] / games[y];
                    yearTable.AddRow(
                        year.ToString(),
                        games[y].ToString(),
                        average.ToString(),
                        "[gold1]" + best[y] + "[/] (" + Markup.Escape(bestName[y]) + ")"
                    );
                }
            }
            AnsiConsole.Write(yearTable);

            Console.WriteLine();
            AnsiConsole.MarkupLine("[bold]Total records:[/] " + count);
            if (undated > 0)
            {
                AnsiConsole.MarkupLine("[dim](" + undated + " old records without a date are not counted here.)[/]");
            }

            ShowRankChart();

            Console.WriteLine();
            Console.Write("Show every record, newest first? (Y/N): ");
            string answer = (Console.ReadLine() ?? "").Trim();
            if (answer.ToLower() != "y")
            {
                return;
            }

            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (dates[j] <= dates[j + 1])
                    {
                        DateTime tempDate = dates[j];
                        dates[j] = dates[j + 1];
                        dates[j + 1] = tempDate;

                        int tempScore = scores[j];
                        scores[j] = scores[j + 1];
                        scores[j + 1] = tempScore;

                        string tempName = names[j];
                        names[j] = names[j + 1];
                        names[j + 1] = tempName;

                        string tempRank = ranks[j];
                        ranks[j] = ranks[j + 1];
                        ranks[j + 1] = tempRank;
                    }
                }
            }

            Console.WriteLine();
            var fullTable = new Table().Border(TableBorder.Simple).BorderStyle(new Style(Color.Maroon));
            fullTable.AddColumn("[yellow]Date[/]");
            fullTable.AddColumn("[yellow]Name[/]");
            fullTable.AddColumn(new TableColumn("[yellow]Score[/]").RightAligned());
            fullTable.AddColumn("[yellow]Rank[/]");

            for (int i = 0; i < count; i++)
            {
                fullTable.AddRow(
                    dates[i].ToString("yyyy-MM-dd"),
                    Markup.Escape(names[i]),
                    scores[i].ToString(),
                    Markup.Escape(ranks[i])
                );
            }
            AnsiConsole.Write(fullTable);
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, the records could not be read.");
        }
    }

    public static bool SaveFeedback(string name, int rating, string comment)
    {
        try
        {
            string when = DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            string cleanName = name.Replace("|", "/");
            string cleanComment = comment.Replace("|", "/");
            Directory.CreateDirectory(FolderPath);
            File.AppendAllText(FeedbackFile, when + " | " + cleanName + " | " + rating + "/5 | " + cleanComment + Environment.NewLine);
            return true;
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, your feedback could not be saved.");
            return false;
        }
    }

    public static void ShowFeedback()
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow bold]PLAYER FEEDBACK (ADMIN)[/]").RuleStyle("maroon"));
        Console.WriteLine();

        if (!File.Exists(FeedbackFile))
        {
            Console.WriteLine("No feedback yet.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(FeedbackFile);
            int shown = 0;
            int ratingTotal = 0;
            int ratingCount = 0;

            foreach (string line in lines)
            {
                if (line.Trim() == "")
                {
                    continue;
                }

                Console.WriteLine(" • " + line);
                shown++;

                string[] parts = line.Split('|');
                if (parts.Length >= 3)
                {
                    int r = 0;
                    if (int.TryParse(parts[2].Trim().Replace("/5", ""), out r))
                    {
                        ratingTotal = ratingTotal + r;
                        ratingCount++;
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("Total feedback: " + shown);
            if (ratingCount > 0)
            {
                Console.WriteLine("Average rating: " + ((double)ratingTotal / ratingCount).ToString("0.0") + " / 5");
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Sorry, the feedback could not be read.");
        }
    }
}

class Program
{
    const int PlayerMaxHp = 100;
    const int PlayerOverhealCap = 125;
    const string AdminPassword = "teknoadmin";
    static int wrongAnswerDamage = 25;
    static int maxRevives = 3;
    static int timeLimitSeconds = 20;
    static int bonusTimeSeconds = 0;
    static string currentDifficulty = "Normal";
    static bool quitRequested = false;

    static int playerHp = PlayerMaxHp;
    static int score = 0;
    static int hintsLeft = 3;
    static int revivesLeft = maxRevives;

    static int[] qMistakes = new int[0];
    static int[] qTimeouts = new int[0];
    static int[] qHints = new int[0];
    static bool[] qSolved = new bool[0];
    static int currentQIdx = 0;

    static ConsoleColor maroon = ConsoleColor.DarkRed;
    static ConsoleColor gold = ConsoleColor.Yellow;

    static void Print(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    static void ShowBossDialogue(Boss boss, string statusBanner, string speech, bool isPlayerWinning)
    {
        string statusColor = isPlayerWinning ? "green bold" : "red bold";
        string speechColor = isPlayerWinning ? "yellow bold italic" : "white bold italic";

        var dialoguePanel = new Panel(
            "[" + statusColor + "]" + Markup.Escape(statusBanner) + "[/]\n\n" +
            "[" + speechColor + "]<< \"" + Markup.Escape(speech) + "\" >>[/]"
        );
        dialoguePanel.Header = new PanelHeader("[gold1 bold] " + Markup.Escape(boss.Name.ToUpper()) + " [/]");
        dialoguePanel.Border = BoxBorder.Heavy;
        dialoguePanel.BorderStyle = new Style(isPlayerWinning ? Color.Gold1 : Color.Red);
        dialoguePanel.Padding = new Padding(2, 1, 2, 1);

        Console.WriteLine();
        AnsiConsole.Write(dialoguePanel);
    }

    static void PausePrompt(string message = "Press Enter to continue...")
    {
        Console.WriteLine();
        AnsiConsole.Markup("[dim]" + Markup.Escape(message) + "[/]");
        Console.ReadLine();
    }

    static void ShowBanner()
    {
        var bannerPanel = new Panel(
            "[yellow bold]   /\\_/\\     T E K N O Q U E S T[/]\n" +
            "[yellow]  ( o.o )    Battle of the Exams[/]\n" +
            "[gold1]   > ^ <     Padayon, Teknoy![/]"
        );
        bannerPanel.Border = BoxBorder.Rounded;
        bannerPanel.BorderStyle = new Style(Color.Maroon);
        bannerPanel.Padding = new Padding(2, 0, 2, 0);
        AnsiConsole.Write(bannerPanel);
    }

    static void Main()
    {
        FileManager.EnsureLeaderboardExists();
        FileManager.PruneOldRecords();

        while (true)
        {
            Console.Clear();
            ShowBanner();
            Console.WriteLine();

            var menuTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderStyle(new Style(Color.Gold1))
                .Title("[yellow bold]MAIN MENU[/]");

            menuTable.AddColumn("[gold1]#[/]");
            menuTable.AddColumn("[white]Action[/]");
            menuTable.AddColumn("[dim]Details[/]");

            menuTable.AddRow("[gold1 bold]1[/]", "New Game", "Start a fresh 4-exam run");
            menuTable.AddRow("[gold1 bold]2[/]", "Continue Saved Game", "Resume your last saved progress");
            menuTable.AddRow("[gold1 bold]3[/]", "Leaderboard", "Top 5 scores & rank chart");
            menuTable.AddRow("[gold1 bold]4[/]", "Records", "3-year exam history & stats");
            menuTable.AddRow("[gold1 bold]5[/]", "Study Notes", "Review flashcards by difficulty");
            menuTable.AddRow("[gold1 bold]6[/]", "Send Feedback", "Rate the game & leave a note");
            menuTable.AddRow("[gold1 bold]7[/]", "Admin: View Feedback", "Password-protected feedback log");
            menuTable.AddRow("[gold1 bold]8[/]", "Exit", "Close TeknoQuest");

            AnsiConsole.Write(menuTable);
            Console.WriteLine();
            Console.Write("Choose (1-8): ");
            string choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1")
            {
                NewGame();
            }
            else if (choice == "2")
            {
                ContinueGame();
            }
            else if (choice == "3")
            {
                FileManager.ShowLeaderboard();
                PausePrompt("Press Enter to return to Main Menu...");
            }
            else if (choice == "4")
            {
                FileManager.ShowRecords();
                PausePrompt("Press Enter to return to Main Menu...");
            }
            else if (choice == "5")
            {
                StudyNotes();
            }
            else if (choice == "6")
            {
                SendFeedback();
                PausePrompt("Press Enter to return to Main Menu...");
            }
            else if (choice == "7")
            {
                AdminViewFeedback();
                PausePrompt("Press Enter to return to Main Menu...");
            }
            else if (choice == "8")
            {
                Console.WriteLine();
                Print("Padayon, Teknoy! Goodbye.", gold);
                break;
            }
            else
            {
                Print("Please type a number from 1 to 8.", maroon);
                System.Threading.Thread.Sleep(700);
            }
        }
    }

    static void NewGame()
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow bold]NEW GAME SETUP[/]").RuleStyle("maroon"));
        Console.WriteLine();

        string name = "";
        while (true)
        {
            Console.Write("Enter your name: ");
            name = (Console.ReadLine() ?? "").Trim();
            if (name != "")
            {
                break;
            }
            Print("Error: Please enter your name before continuing.", maroon);
            Console.WriteLine();
        }

        ChooseDifficulty();
        ResetGame();

        Console.Clear();
        var briefPanel = new Panel(
            "[yellow bold]Welcome, " + Markup.Escape(name) + "![/] ([cyan]" + currentDifficulty + " Mode[/])\n\n" +
            "• Defeat [bold]4 exam bosses[/] by answering all of their questions.\n" +
            "• Your HP carries over between exams—heal or overheal at the Canteen!\n" +
            "• Each wrong answer or timeout costs [red bold]" + wrongAnswerDamage + " HP[/] ([yellow]" + timeLimitSeconds + "s[/] per question).\n" +
            "• Type [gold1 bold]H[/] for a hint (-5 pts, 3 per run) or [gold1 bold]Q[/] to save & quit.\n" +
            "• You have [green bold]" + maxRevives + " revive(s)[/] if your HP drops to 0."
        );
        briefPanel.Header = new PanelHeader("[gold1] EXAM BRIEFING [/]");
        briefPanel.Border = BoxBorder.Rounded;
        briefPanel.BorderStyle = new Style(Color.Gold1);
        briefPanel.Padding = new Padding(2, 1, 2, 1);
        AnsiConsole.Write(briefPanel);

        PausePrompt("Press Enter to face the first boss...");
        PlayGame(name, 0);
    }

    static void ChooseDifficulty()
    {
        while (true)
        {
            Console.WriteLine();
            var diffTable = new Table()
                .Border(TableBorder.Rounded)
                .BorderStyle(new Style(Color.Gold1))
                .Title("[yellow bold]SELECT DIFFICULTY[/]");

            diffTable.AddColumn("[gold1]#[/]");
            diffTable.AddColumn("[white]Mode[/]");
            diffTable.AddColumn("[white]Timer[/]");
            diffTable.AddColumn("[white]Wrong Penalty[/]");
            diffTable.AddColumn("[white]Revives[/]");

            diffTable.AddRow("[gold1 bold]1[/]", "[green]Easy[/]", "30s", "10 HP", "3");
            diffTable.AddRow("[gold1 bold]2[/]", "[yellow]Normal[/]", "20s", "25 HP", "3");
            diffTable.AddRow("[gold1 bold]3[/]", "[red]Hard[/]", "10s", "50 HP", "1");

            AnsiConsole.Write(diffTable);
            Console.WriteLine();
            Console.Write("Choose (1-3): ");
            string choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1")
            {
                ApplyDifficulty("Easy");
                break;
            }
            else if (choice == "2")
            {
                ApplyDifficulty("Normal");
                break;
            }
            else if (choice == "3")
            {
                ApplyDifficulty("Hard");
                break;
            }
            Print("Please choose 1, 2, or 3.", maroon);
        }
    }

    static void ApplyDifficulty(string diff)
    {
        currentDifficulty = diff;
        if (diff == "Easy")
        {
            timeLimitSeconds = 30;
            wrongAnswerDamage = 10;
            maxRevives = 3;
        }
        else if (diff == "Hard")
        {
            timeLimitSeconds = 10;
            wrongAnswerDamage = 50;
            maxRevives = 1;
        }
        else
        {
            currentDifficulty = "Normal";
            timeLimitSeconds = 20;
            wrongAnswerDamage = 25;
            maxRevives = 3;
        }
    }

    static void ContinueGame()
    {
        SaveData? data = FileManager.LoadGame();

        if (data == null)
        {
            Console.WriteLine();
            Print("No valid saved game found. Start a New Game first.", maroon);
            PausePrompt("Press Enter to return...");
            return;
        }

        ApplyDifficulty(data.Difficulty);
        score = data.Score;
        hintsLeft = data.HintsLeft;
        revivesLeft = data.RevivesLeft;
        playerHp = data.PlayerHp;
        bonusTimeSeconds = 0;

        Console.Clear();
        Print("Welcome back, " + data.PlayerName + "! (" + currentDifficulty + " Mode, HP: " + playerHp + ") Continuing at boss "
              + (data.BossesDefeated + 1) + " of 4.", gold);
        PausePrompt("Press Enter to resume battle...");

        PlayGame(data.PlayerName, data.BossesDefeated, data.QuestionIndex);
    }

    static void ResetGame()
    {
        playerHp = PlayerMaxHp;
        score = 0;
        hintsLeft = 3;
        revivesLeft = maxRevives;
        bonusTimeSeconds = 0;
    }

    static void PlayGame(string name, int startIndex, int startQuestionIndex = 0)
    {
        Boss[] bosses = CreateBosses(true);

        int maxScore = 0;
        foreach (Boss b in bosses)
        {
            foreach (Question q in b.Questions)
            {
                maxScore = maxScore + q.Damage;
            }
        }

        int i = startIndex;
        int currentQStart = startQuestionIndex;

        while (i < bosses.Length)
        {
            int scoreBefore = score;

            bosses[i].Hp = bosses[i].MaxHp;
            for (int qIdx = 0; qIdx < currentQStart; qIdx++)
            {
                bosses[i].Hp -= bosses[i].Questions[qIdx].Damage;
            }

            quitRequested = false;
            int stoppedAtQuestion = Fight(bosses[i], currentQStart);
            bonusTimeSeconds = 0;

            if (quitRequested)
            {
                FileManager.SaveGame(new SaveData(name, score, hintsLeft, revivesLeft, i, currentDifficulty, stoppedAtQuestion, playerHp));
                if (score > 0)
                {
                    string partialRank = GetRank(score, maxScore);
                    FileManager.SaveScore(name, score, partialRank);
                }
                Console.WriteLine();
                Print("Progress saved. See you next time, " + name + "! Choose Continue to resume.", gold);
                PausePrompt("Press Enter to return to Main Menu...");
                return;
            }

            int attemptedStart = currentQStart;
            currentQStart = 0;

            if (playerHp <= 0)
            {
                ShowBossDialogue(bosses[i], "YOU RAN OUT OF HP! DEFEATED!", bosses[i].PlayerDeathTaunt, false);
                ShowBossBattleFeedback(name, bosses[i], i, false, attemptedStart);
                score = scoreBefore;

                if (AskRevive())
                {
                    revivesLeft--;
                    playerHp = PlayerMaxHp;
                    Boss[] freshBosses = CreateBosses(true);
                    bosses[i] = freshBosses[i];
                    Console.WriteLine();
                    Print("You revived with 100 HP! Facing " + bosses[i].Name + " again with a fresh exam set. Revives left: " + revivesLeft, gold);
                    PausePrompt("Press Enter to re-enter the exam...");
                    continue;
                }

                if (score > 0)
                {
                    string failedRank = GetRank(score, maxScore);
                    FileManager.SaveScore(name, score, failedRank);
                    Print("Your run score (" + score + " pts) was recorded.", gold);
                }

                ResetGame();
                bosses = CreateBosses(true);
                i = 0;
                FileManager.DeleteSave();
                Print("Starting over from the first boss...", maroon);
                PausePrompt("Press Enter to restart...");
                continue;
            }

            ShowBossDialogue(bosses[i], bosses[i].Name.ToUpper() + " DEFEATED! (Remaining HP: " + playerHp + ")", bosses[i].DefeatedReaction, true);
            ShowBossBattleFeedback(name, bosses[i], i, true, attemptedStart);

            if (i < bosses.Length - 1)
            {
                PausePrompt("Press Enter to visit the Teknoy Canteen Shop...");
                OpenCanteenShop();
                FileManager.SaveGame(new SaveData(name, score, hintsLeft, revivesLeft, i + 1, currentDifficulty, 0, playerHp));
                Console.WriteLine();
                Print("Progress saved.", gold);

                Console.Write("Press Enter for the next exam, or type Q to save and quit: ");
                string reply = (Console.ReadLine() ?? "").Trim();
                if (reply.ToLower() == "q")
                {
                    if (score > 0)
                    {
                        string partialRank = GetRank(score, maxScore);
                        FileManager.SaveScore(name, score, partialRank);
                    }
                    Print("See you next time, " + name + "! Choose Continue to resume.", gold);
                    PausePrompt("Press Enter to return to Main Menu...");
                    return;
                }
            }

            i++;
        }

        string rank = ShowResult(name, maxScore);
        FileManager.SaveScore(name, score, rank);
        Print("Your score was added to the leaderboard.", gold);
        FileManager.DeleteSave();
        PausePrompt("Press Enter to return to Main Menu...");
    }

    static void OpenCanteenShop()
    {
        while (true)
        {
            Console.Clear();
            AnsiConsole.Write(new Rule("[yellow bold]TEKNOY CANTEEN SHOP[/]").RuleStyle("gold1"));
            Console.WriteLine();

            string hpColor = playerHp > 100 ? "cyan bold" : (playerHp > 50 ? "green bold" : (playerHp > 25 ? "yellow bold" : "red bold"));

            var statusBar = new Panel(
                "[white]Score (Currency):[/] [gold1 bold]" + score + " pts[/]    " +
                "[dim]|[/]    [white]Current HP:[/] [" + hpColor + "]" + playerHp + "/" + PlayerOverhealCap + "[/]    " +
                "[dim]|[/]    [white]Hints:[/] [cyan bold]" + hintsLeft + "/3[/]    " +
                "[dim]|[/]    [white]Timer Bonus:[/] [green bold]+" + bonusTimeSeconds + "s[/]"
            );
            statusBar.Border = BoxBorder.Rounded;
            statusBar.BorderStyle = new Style(Color.Maroon);
            AnsiConsole.Write(statusBar);
            Console.WriteLine();

            var shopTable = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(Color.Gold1));
            shopTable.AddColumn("[gold1]#[/]");
            shopTable.AddColumn("[white]Item[/]");
            shopTable.AddColumn(new TableColumn("[yellow]Cost[/]").RightAligned());
            shopTable.AddColumn("[white]Effect[/]");

            shopTable.AddRow("[gold1 bold]1[/]", "Siomai sa Tisa", "15 pts", "Heal [green]+25 HP[/] (can overheal up to [cyan]125 HP[/])");
            shopTable.AddRow("[gold1 bold]2[/]", "Extra Kodigo Hint", "20 pts", "Gain [cyan]+1 Hint[/] (max 3)");
            shopTable.AddRow("[gold1 bold]3[/]", "3-in-1 Coffee Shot", "20 pts", "Gain [green]+10 seconds[/] per question on next boss");
            shopTable.AddRow("[gold1 bold]4[/]", "Leave Canteen", "-", "Proceed to next exam");

            AnsiConsole.Write(shopTable);
            Console.WriteLine();
            Console.Write("Buy item (1-4): ");
            string pick = (Console.ReadLine() ?? "").Trim();

            if (pick == "1")
            {
                if (playerHp >= PlayerOverhealCap)
                {
                    Print("You are already at maximum overheal (" + PlayerOverhealCap + " HP)!", maroon);
                }
                else if (score >= 15)
                {
                    score -= 15;
                    int oldHp = playerHp;
                    playerHp = Math.Min(PlayerOverhealCap, playerHp + 25);
                    int healed = playerHp - oldHp;
                    Print("Delicious! You ate Siomai sa Tisa (+" + healed + " HP). Current HP: " + playerHp + "/" + PlayerOverhealCap + "!", gold);
                }
                else
                {
                    Print("Not enough points (need 15 pts).", maroon);
                }
                System.Threading.Thread.Sleep(900);
            }
            else if (pick == "2")
            {
                if (hintsLeft >= 3)
                {
                    Print("You already have the maximum of 3 hints!", maroon);
                }
                else if (score >= 20)
                {
                    score -= 20;
                    hintsLeft++;
                    Print("Purchased +1 Hint! Hints left: " + hintsLeft, gold);
                }
                else
                {
                    Print("Not enough points (need 20 pts).", maroon);
                }
                System.Threading.Thread.Sleep(900);
            }
            else if (pick == "3")
            {
                if (score >= 20)
                {
                    score -= 20;
                    bonusTimeSeconds += 10;
                    Print("Caffeine rush! +" + bonusTimeSeconds + "s added to the next boss timer!", gold);
                }
                else
                {
                    Print("Not enough points (need 20 pts).", maroon);
                }
                System.Threading.Thread.Sleep(900);
            }
            else if (pick == "4")
            {
                break;
            }
            else
            {
                Print("Please choose 1 to 4.", maroon);
                System.Threading.Thread.Sleep(700);
            }
        }
    }

    static void ShowBossBattleFeedback(string name, Boss boss, int bossIndex, bool won, int startQuestionIndex)
    {
        Console.WriteLine();
        AnsiConsole.Write(new Rule("[yellow bold]LESSON FEEDBACK: " + Markup.Escape(boss.Name) + "[/]").RuleStyle("gold1"));
        Console.WriteLine();

        var feedbackTable = new Table().Border(TableBorder.Rounded).BorderStyle(new Style(Color.Maroon));
        feedbackTable.AddColumn("[white]Status[/]");
        feedbackTable.AddColumn("[white]Lesson / Topic[/]");
        feedbackTable.AddColumn("[white]Notes[/]");

        int rowCount = 0;

        for (int qIdx = startQuestionIndex; qIdx < boss.Questions.Length; qIdx++)
        {
            string lesson = boss.Questions[qIdx].Topic != "" ? boss.Questions[qIdx].Topic : "Question " + (qIdx + 1);
            bool hadStruggle = qMistakes[qIdx] > 0 || qTimeouts[qIdx] > 0 || qHints[qIdx] > 0;

            if (qSolved[qIdx] && !hadStruggle)
            {
                feedbackTable.AddRow(
                    "[green bold]STRONG[/]",
                    "[green]" + Markup.Escape(lesson) + "[/]",
                    "Answered cleanly on the first try"
                );
                rowCount++;
            }
            else if (hadStruggle)
            {
                string reason = "";
                if (qMistakes[qIdx] > 0) reason += qMistakes[qIdx] + " wrong";
                if (qTimeouts[qIdx] > 0) reason += (reason != "" ? ", " : "") + qTimeouts[qIdx] + " timeout";
                if (qHints[qIdx] > 0) reason += (reason != "" ? ", " : "") + qHints[qIdx] + " hint used";

                feedbackTable.AddRow(
                    "[red bold]STUDY MORE[/]",
                    "[yellow]" + Markup.Escape(lesson) + "[/] (" + reason + ")",
                    Markup.Escape(boss.Questions[qIdx].Explanation)
                );
                rowCount++;
            }
        }

        if (rowCount > 0)
        {
            AnsiConsole.Write(feedbackTable);
        }
        else
        {
            Console.WriteLine("No completed lessons recorded in this attempt.");
        }
    }

    static bool AskRevive()
    {
        if (revivesLeft <= 0)
        {
            Console.WriteLine();
            Print("You have no revives left! You have to start over from the first boss.", maroon);
            PausePrompt("Press Enter to continue...");
            return false;
        }

        while (true)
        {
            Console.WriteLine();
            Print("What do you want to do?", gold);
            Console.WriteLine("  1. Revive (" + revivesLeft + " left) - try this boss again with 100 HP");
            Console.WriteLine("  2. Start over from the first boss");
            Console.WriteLine();
            Console.Write("Choose (1-2): ");
            string choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1")
            {
                return true;
            }
            if (choice == "2")
            {
                return false;
            }
            Print("Please choose 1 or 2.", maroon);
        }
    }

    static string BuildHpBar(int current, int max, string colorTag)
    {
        int totalBlocks = 14;
        int filled = max > 0 ? (int)Math.Round((double)Math.Max(0, current) / max * totalBlocks) : 0;
        filled = Math.Min(totalBlocks, filled);
        string bar = new string('█', filled) + new string('░', totalBlocks - filled);
        return "[" + colorTag + "]" + bar + "[/] " + current + "/" + max;
    }

    static void ShowCombatHud(Boss boss, int questionNum, int totalQuestions)
    {
        int displayMaxHp = Math.Max(PlayerMaxHp, playerHp);
        string pColor = playerHp > 100 ? "cyan" : (playerHp > 50 ? "green" : (playerHp > 25 ? "yellow" : "red"));

        var hudTable = new Table()
            .Border(TableBorder.Rounded)
            .BorderStyle(new Style(Color.Grey))
            .Title("[dim]Question " + questionNum + " of " + totalQuestions + "[/]");

        hudTable.AddColumn("[gold1 bold]TEKNOY HP[/]");
        hudTable.AddColumn("[red bold]BOSS HP[/]");
        hudTable.AddColumn("[cyan bold]TRIES[/]");
        hudTable.AddColumn("[yellow bold]SCORE[/]");
        hudTable.AddColumn("[white bold]HINTS[/]");

        hudTable.AddRow(
            BuildHpBar(playerHp, displayMaxHp, pColor),
            BuildHpBar(boss.Hp, boss.MaxHp, "red"),
            "[cyan]" + TriesLeft() + "[/]",
            "[gold1]" + score + "[/]",
            "[white]" + hintsLeft + "/3[/]"
        );

        AnsiConsole.Write(hudTable);
    }

    static void ShowQuestionCard(Question q)
    {
        string body = "[white bold]" + Markup.Escape(q.Prompt) + "[/]";
        if (q.Options.Length > 0)
        {
            body += "\n";
            for (int i = 0; i < q.Options.Length; i++)
            {
                char letter = (char)('A' + i);
                body += "\n   [gold1 bold]" + letter + ".[/] " + Markup.Escape(q.Options[i]);
            }
        }

        var qPanel = new Panel(body);
        qPanel.Border = BoxBorder.Rounded;
        qPanel.BorderStyle = new Style(Color.Gold1);
        qPanel.Padding = new Padding(2, 1, 2, 1);
        AnsiConsole.Write(qPanel);
        Console.WriteLine();
    }

    static int Fight(Boss boss, int startQuestionIndex = 0)
    {
        qMistakes = new int[boss.Questions.Length];
        qTimeouts = new int[boss.Questions.Length];
        qHints = new int[boss.Questions.Length];
        qSolved = new bool[boss.Questions.Length];

        Console.Clear();
        var bossPanel = new Panel(
            "[red bold]" + Markup.Escape(boss.Art) + "[/]\n\n" +
            "[italic yellow]\"" + Markup.Escape(boss.IntroTaunt) + "\"[/]"
        );
        bossPanel.Header = new PanelHeader("[yellow bold] BOSS: " + Markup.Escape(boss.Name) + " [/]");
        bossPanel.Border = BoxBorder.Double;
        bossPanel.BorderStyle = new Style(Color.Maroon);
        bossPanel.Padding = new Padding(2, 1, 2, 1);
        AnsiConsole.Write(bossPanel);
        Console.WriteLine();

        for (int qIndex = startQuestionIndex; qIndex < boss.Questions.Length; qIndex++)
        {
            if (playerHp <= 0 || quitRequested)
            {
                return qIndex;
            }

            currentQIdx = qIndex;
            Question q = boss.Questions[qIndex];

            ShowCombatHud(boss, qIndex + 1, boss.Questions.Length);
            ShowQuestionCard(q);

            AskQuestion(boss, q, qIndex + 1, boss.Questions.Length);

            if (quitRequested)
            {
                return qIndex;
            }

            if (playerHp > 0 && qIndex < boss.Questions.Length - 1)
            {
                Console.WriteLine();
                AnsiConsole.Write(new Rule().RuleStyle("dim"));
                Console.WriteLine();
            }
        }

        return boss.Questions.Length;
    }

    static int TriesLeft()
    {
        return (playerHp + wrongAnswerDamage - 1) / wrongAnswerDamage;
    }

    static void AskQuestion(Boss boss, Question q, int qNum, int totalQ)
    {
        int effectiveTimeLimit = timeLimitSeconds + bonusTimeSeconds;

        while (true)
        {
            string? rawInput = ReadLineWithTimeout(effectiveTimeLimit);

            if (rawInput == null)
            {
                qTimeouts[currentQIdx]++;
                playerHp = Math.Max(0, playerHp - wrongAnswerDamage);
                ShowBossDialogue(boss, "TIME'S UP! Too slow! You lose " + wrongAnswerDamage + " HP.", boss.GetRandomMockReaction(), false);

                if (playerHp <= 0)
                {
                    Console.WriteLine();
                    Print("  Correct answer: " + GetCorrectAnswer(q), gold);
                    Console.WriteLine("  Why: " + q.Explanation);
                    break;
                }

                Console.WriteLine();
                ShowCombatHud(boss, qNum, totalQ);
                Console.WriteLine();
                continue;
            }

            string input = rawInput.Trim();

            if (input.ToLower() == "q")
            {
                quitRequested = true;
                break;
            }

            if (input.ToLower() == "h")
            {
                Console.WriteLine();
                if (hintsLeft > 0)
                {
                    qHints[currentQIdx]++;
                    hintsLeft--;
                    score = Math.Max(0, score - 5);
                    Print("  Hint: " + q.Hint + " (hints left: " + hintsLeft + ")", gold);
                }
                else
                {
                    Print("  No hints left!", maroon);
                }
                Console.WriteLine();
                continue;
            }

            if (currentDifficulty == "Hard")
            {
                System.Threading.Thread.Sleep(250);
            }

            if (input.ToLower() == q.Answer.ToLower())
            {
                qSolved[currentQIdx] = true;
                boss.Hp = boss.Hp - q.Damage;
                score = score + q.Damage;
                ShowBossDialogue(boss, "DIRECT HIT! You deal " + q.Damage + " damage!", boss.GetRandomHitReaction(), true);
                AnsiConsole.MarkupLine("[dim]  Why: " + Markup.Escape(q.Explanation) + "[/]");
                break;
            }

            qMistakes[currentQIdx]++;
            playerHp = Math.Max(0, playerHp - wrongAnswerDamage);
            ShowBossDialogue(boss, "WRONG ANSWER! You lose " + wrongAnswerDamage + " HP.", boss.GetRandomMockReaction(), false);

            if (playerHp <= 0)
            {
                Console.WriteLine();
                Print("  Correct answer: " + GetCorrectAnswer(q), gold);
                Console.WriteLine("  Why: " + q.Explanation);
                break;
            }

            Console.WriteLine();
            ShowCombatHud(boss, qNum, totalQ);
            Console.WriteLine();
        }
    }

    static string? ReadLineWithTimeout(int seconds)
    {
        string input = "";
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int lastShown = -1;

        while (true)
        {
            int remaining = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);

            if (remaining <= 0)
            {
                Console.WriteLine();
                return null;
            }

            if (remaining != lastShown)
            {
                lastShown = remaining;
                Console.Write("\rYour answer (H = hint, Q = save & quit) [" + remaining.ToString("D2") + "s]: " + input + "   ");
                Console.Write("\b\b\b");
            }

            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return input;
                }
                else if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input = input.Substring(0, input.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    input += key.KeyChar;
                    Console.Write(key.KeyChar);
                }
            }

            System.Threading.Thread.Sleep(30);
        }
    }

    static string GetCorrectAnswer(Question q)
    {
        if (q.Options.Length > 0)
        {
            int index = q.Answer.ToUpper()[0] - 'A';
            return q.Answer.ToUpper() + ". " + q.Options[index];
        }
        return q.Answer;
    }

    static string GetRank(int currentScore, int maxScore)
    {
        int percent = maxScore > 0 ? currentScore * 100 / maxScore : 0;
        if (percent >= 90) return "Teknoy Graduate";
        if (percent >= 70) return "Senior";
        if (percent >= 50) return "Junior";
        if (percent >= 30) return "Sophomore";
        return "Freshman";
    }

    static string ShowResult(string name, int maxScore)
    {
        Console.Clear();
        int percent = maxScore > 0 ? score * 100 / maxScore : 0;
        string rank = GetRank(score, maxScore);

        var resultPanel = new Panel(
            "[yellow bold]YOU SAVED THE CAMPUS CODE, " + Markup.Escape(name.ToUpper()) + "![/]\n\n" +
            "[white]Final Score:[/] [gold1 bold]" + score + " / " + maxScore + " (" + percent + "%)[/]\n" +
            "[white]Teknoy Rank:[/] [cyan bold]" + rank + "[/]"
        );
        resultPanel.Header = new PanelHeader("[gold1 bold] VICTORY [/]");
        resultPanel.Border = BoxBorder.Double;
        resultPanel.BorderStyle = new Style(Color.Gold1);
        resultPanel.Padding = new Padding(3, 1, 3, 1);
        AnsiConsole.Write(resultPanel);
        Console.WriteLine();

        return rank;
    }

    static void StudyNotes()
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow bold]STUDY NOTES (FLASHCARDS)[/]").RuleStyle("maroon"));
        Console.WriteLine();

        string setChoice = "";
        while (true)
        {
            Console.WriteLine("Which question set do you want to study?");
            Console.WriteLine("  1. Easy");
            Console.WriteLine("  2. Normal");
            Console.WriteLine("  3. Hard");
            Console.WriteLine();
            Console.Write("Choose (1-3): ");
            setChoice = (Console.ReadLine() ?? "").Trim();

            if (setChoice == "1" || setChoice == "2" || setChoice == "3")
            {
                break;
            }
            Print("Please choose 1, 2, or 3.", maroon);
        }

        string savedDifficulty = currentDifficulty;
        if (setChoice == "1") currentDifficulty = "Easy";
        else if (setChoice == "3") currentDifficulty = "Hard";
        else currentDifficulty = "Normal";
        Boss[] studyBosses = CreateBosses(false);
        currentDifficulty = savedDifficulty;

        while (true)
        {
            Console.Clear();
            AnsiConsole.Write(new Rule("[yellow bold]STUDY NOTES — SELECT EXAM[/]").RuleStyle("gold1"));
            Console.WriteLine();

            for (int n = 0; n < studyBosses.Length; n++)
            {
                Console.WriteLine("  " + (n + 1) + ". " + studyBosses[n].Name);
            }
            Console.WriteLine("  5. Study all exams");
            Console.WriteLine("  6. Back to main menu");
            Console.WriteLine();
            Console.Write("Choose (1-6): ");
            string pick = (Console.ReadLine() ?? "").Trim();

            if (pick == "6")
            {
                return;
            }
            else if (pick == "5")
            {
                for (int n = 0; n < studyBosses.Length; n++)
                {
                    if (!StudyBoss(studyBosses[n]))
                    {
                        break;
                    }
                }
            }
            else if (pick == "1" || pick == "2" || pick == "3" || pick == "4")
            {
                StudyBoss(studyBosses[int.Parse(pick) - 1]);
            }
            else
            {
                Print("Please choose 1 to 6.", maroon);
                System.Threading.Thread.Sleep(700);
            }
        }
    }

    static bool StudyBoss(Boss boss)
    {
        for (int n = 0; n < boss.Questions.Length; n++)
        {
            Console.Clear();
            Question q = boss.Questions[n];

            AnsiConsole.Write(new Rule("[yellow bold]" + Markup.Escape(boss.Name) + " — Card " + (n + 1) + " of " + boss.Questions.Length + "[/]").RuleStyle("maroon"));
            Console.WriteLine();

            ShowQuestionCard(q);

            Console.Write("Press Enter to flip card (or Q to stop): ");
            string flip = (Console.ReadLine() ?? "").Trim();
            if (flip.ToLower() == "q")
            {
                return false;
            }

            string note = q.Notes != "" ? q.Notes : q.Explanation;

            Console.WriteLine();
            var answerPanel = new Panel(
                "[gold1 bold]ANSWER:[/] [green bold]" + Markup.Escape(GetCorrectAnswer(q)) + "[/]\n\n" +
                "[white bold]NOTES:[/]  " + Markup.Escape(note) + "\n" +
                "[dim]TIP:    " + Markup.Escape(q.Hint) + "[/]"
            );
            answerPanel.Border = BoxBorder.Rounded;
            answerPanel.BorderStyle = new Style(Color.Green);
            answerPanel.Padding = new Padding(2, 1, 2, 1);
            AnsiConsole.Write(answerPanel);

            Console.WriteLine();
            Console.Write("Press Enter for next card (or Q to stop): ");
            string next = (Console.ReadLine() ?? "").Trim();
            if (next.ToLower() == "q")
            {
                return false;
            }
        }

        Console.WriteLine();
        Print("End of " + boss.Name + " notes.", gold);
        PausePrompt("Press Enter to continue...");
        return true;
    }

    static void SendFeedback()
    {
        Console.Clear();
        AnsiConsole.Write(new Rule("[yellow bold]SEND FEEDBACK[/]").RuleStyle("maroon"));
        Console.WriteLine();

        Console.Write("Your name (press Enter to stay anonymous): ");
        string name = (Console.ReadLine() ?? "").Trim();
        if (name == "")
        {
            name = "Anonymous";
        }

        int rating = 0;
        while (true)
        {
            Console.Write("Rate the game from 1 (bad) to 5 (great): ");
            string text = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(text, out rating) && rating >= 1 && rating <= 5)
            {
                break;
            }
            Print("Please type a number from 1 to 5.", maroon);
        }

        Console.Write("Your comment or suggestion: ");
        string comment = (Console.ReadLine() ?? "").Trim();
        if (comment == "")
        {
            comment = "(no comment)";
        }

        Console.WriteLine();
        if (FileManager.SaveFeedback(name, rating, comment))
        {
            Print("Thank you for your feedback, " + name + "!", gold);
        }
    }

    static void AdminViewFeedback()
    {
        Console.WriteLine();
        Console.Write("Admin password: ");
        string typed = (Console.ReadLine() ?? "").Trim();

        if (typed == AdminPassword)
        {
            FileManager.ShowFeedback();
        }
        else
        {
            Print("Wrong password.", maroon);
        }
    }

    static Question[] PickRandomQuestions(Question[] pool, int count)
    {
        Question[] copy = (Question[])pool.Clone();
        for (int i = copy.Length - 1; i > 0; i--)
        {
            int j = Random.Shared.Next(i + 1);
            Question temp = copy[i];
            copy[i] = copy[j];
            copy[j] = temp;
        }
        int take = Math.Min(count, copy.Length);
        Question[] picked = new Question[take];
        Array.Copy(copy, picked, take);
        return picked;
    }

    static Boss[] CreateBosses(bool randomize = false)
    {
        Question[] prelims;
        Question[] midterms;
        Question[] prefinals;
        Question[] finals;

        if (currentDifficulty == "Easy")
        {
            prelims = new Question[]
            {
                new Question("Which symbol ends most statements in C#?",
                    new string[] { ":", ";", ".", "," }, "B",
                    "Look at the end of Console.WriteLine();",
                    "A semicolon (;) ends statements in C#.", 20, "", "C# Syntax & Semicolons"),

                new Question("Declare an integer variable:\n   ___ score = 100;",
                    new string[0], "int",
                    "Short for integer.",
                    "int stores whole numbers.", 30, "", "Variables & Data Types"),

                new Question("Which method prints text and moves to a new line?",
                    new string[] { "Console.WriteLine()", "Console.ReadLine()", "Console.Print()", "Console.Show()" }, "A",
                    "Write + Line.",
                    "Console.WriteLine() outputs a line of text.", 20, "", "Console Input/Output"),

                new Question("Which data type stores text like \"Teknoy\"?",
                    new string[] { "char", "string", "bool", "double" }, "B",
                    "A sequence of characters in double quotes.",
                    "string stores text values in C#.", 25, "", "Strings & Text Data")
            };

            midterms = new Question[]
            {
                new Question("Which keyword defines a class in C#?",
                    new string[] { "struct", "class", "object", "void" }, "B",
                    "Used before the class name, like ___ Boss.",
                    "The class keyword declares a class blueprint.", 20, "", "Classes & Blueprints"),

                new Question("Make the member accessible everywhere:\n   ___ string Name;",
                    new string[0], "public",
                    "The opposite of private.",
                    "public allows access from any other class.", 30, "", "Access Modifiers"),

                new Question("Which return type means a method returns no value?",
                    new string[] { "null", "empty", "void", "none" }, "C",
                    "Seen in static ___ Main().",
                    "void indicates a method does not return a value.", 25, "", "Methods & Return Types")
            };

            prefinals = new Question[]
            {
                new Question("Which keyword refers to the current object instance?",
                    new string[] { "self", "this", "me", "base" }, "B",
                    "Starts with 't'.",
                    "this refers to the current instance of the class.", 30, "", "Object Instances (this)"),

                new Question("Access the parent class constructor or method:\n   ___();",
                    new string[0], "base",
                    "The foundation of a derived class.",
                    "base accesses members of the parent (base) class.", 30, "", "Inheritance & Base Constructors"),

                new Question("Which keyword creates a fixed-size collection of elements?",
                    new string[] { "int[]", "int{}", "int()", "int<>" }, "A",
                    "Uses square brackets after the type.",
                    "Square brackets [] declare an array in C#.", 30, "", "Arrays & Collections")
            };

            finals = new Question[]
            {
                new Question("Which block catches and handles an error?",
                    new string[] { "try", "catch", "finally", "check" }, "B",
                    "You ___ an exception when it is thrown.",
                    "catch handles exceptions thrown inside the try block.", 30, "", "Exception Handling"),

                new Question("Check if a file exists:\n   if (File.___(path))",
                    new string[0], "Exists",
                    "Returns true if the file is there.",
                    "File.Exists(path) checks whether a file exists.", 40, "", "File Handling (System.IO)"),

                new Question("Which namespace contains the File and Path classes?",
                    new string[] { "System.Text", "System.IO", "System.File", "System.Data" }, "B",
                    "IO stands for Input/Output.",
                    "System.IO provides File, Directory, and Path classes.", 35, "", "System.IO Namespace")
            };
        }
        else if (currentDifficulty == "Hard")
        {
            prelims = new Question[]
            {
                new Question("What does this print?\n   int a = 7, b = 2; Console.WriteLine(a / b);",
                    new string[] { "3.5", "3", "4", "1" }, "B",
                    "Both variables are int, so decimal parts are dropped.",
                    "Integer division 7 / 2 truncates the remainder and gives 3.", 20, "", "Integer Division & Type Casting"),

                new Question("Get the remainder of 10 divided by 3:\n   int rem = 10 ___ 3;",
                    new string[0], "%",
                    "The modulus operator.",
                    "% returns the remainder of integer division (1).", 30, "", "Arithmetic & Modulus Operators"),

                new Question("What is the value of x?\n   int x = 5; int y = x++;",
                    new string[] { "x is 5", "x is 6", "y is 6", "Error" }, "B",
                    "Post-increment assigns first, then adds 1 to x.",
                    "y gets 5, and x is incremented to 6.", 20, "", "Increment & Decrement Operators"),

                new Question("Which operator safely returns the left operand if not null, otherwise the right?",
                    new string[] { "?.", "??", "::", "&&" }, "B",
                    "Null-coalescing operator.",
                    "?? returns the left side if non-null, otherwise the fallback value.", 25, "", "Null-Coalescing Operator (??)")
            };

            midterms = new Question[]
            {
                new Question("Which modifier prevents a class from being inherited?",
                    new string[] { "static", "sealed", "private", "abstract" }, "B",
                    "Think of closing it off completely.",
                    "A sealed class cannot be used as a base class.", 20, "", "Sealed Classes & Inheritance Control"),

                new Question("Allow a property to be read outside, but set only inside the class:\n   public int Hp { get; ___ set; }",
                    new string[0], "private",
                    "Restrict the setter to the same class.",
                    "private set protects the property from outside modification.", 30, "", "Properties & Encapsulation"),

                new Question("Which keyword defines a read-only field initialized at declaration or in a constructor?",
                    new string[] { "const", "readonly", "static", "fixed" }, "B",
                    "Can be assigned inside a constructor.",
                    "readonly fields can only be set when declared or in a constructor.", 25, "", "Readonly vs Const Fields")
            };

            prefinals = new Question[]
            {
                new Question("Which keyword implements a virtual method in a child class?",
                    new string[] { "virtual", "override", "new", "extends" }, "B",
                    "Pairs with virtual in the parent class.",
                    "override provides a new implementation of an inherited virtual method.", 30, "", "Polymorphism & Method Overriding"),

                new Question("Force child classes to implement a method with no body here:\n   public ___ void Attack();",
                    new string[0], "abstract",
                    "Used for incomplete base classes and methods.",
                    "abstract methods have no body and must be overridden by derived classes.", 30, "", "Abstraction & Abstract Methods"),

                new Question("Which keyword defines a contract of methods/properties with no implementation?",
                    new string[] { "abstract", "interface", "struct", "delegate" }, "B",
                    "Often named starting with 'I', like IDisposable.",
                    "An interface defines a contract that implementing classes must fulfill.", 30, "", "Interfaces & Contracts")
            };

            finals = new Question[]
            {
                new Question("Which keyword manually triggers an exception?",
                    new string[] { "catch", "raise", "throw", "error" }, "C",
                    "You ___ a new Exception().",
                    "throw signals that an exception has occurred.", 30, "", "Throwing Custom Exceptions"),

                new Question("Write all lines of a string array to a file:\n   File.___(path, lines);",
                    new string[0], "WriteAllLines",
                    "Opposite of File.ReadAllLines.",
                    "File.WriteAllLines writes each string element as a line in the file.", 40, "", "File Writing (System.IO)"),

                new Question("Append text to an existing file without overwriting it:\n   File.___(path, text);",
                    new string[0], "AppendAllText",
                    "Append + All + Text.",
                    "File.AppendAllText adds text to the end of a file.", 35, "", "Appending to Files (System.IO)")
            };
        }
        else
        {
            prelims = new Question[]
            {
                new Question("What does this print?\n   int x = 5; x += 3; Console.WriteLine(x);",
                    new string[] { "5", "8", "53", "Error" }, "B",
                    "+= adds the right side to the variable.",
                    "x += 3 means x = x + 3, so 5 + 3 = 8.", 20, "", "Assignment Operators"),

                new Question("Complete the loop so it prints 1 to 5:\n   for (int i = 1; i ___ 5; i++)",
                    new string[0], "<=",
                    "Should 5 be included?",
                    "<= keeps looping while i is less than or equal to 5.", 30, "", "Loops & Conditions"),

                new Question("Which data type stores true or false?",
                    new string[] { "bool", "string", "int", "char" }, "A",
                    "Named after George Boole.",
                    "bool holds only true or false.", 20, "", "Boolean Logic & Data Types"),

                new Question("Which keyword exits a loop immediately?",
                    new string[] { "stop", "exit", "break", "continue" }, "C",
                    "Also used at the end of switch cases.",
                    "break immediately terminates the enclosing loop.", 25, "", "Loop Control (break)")
            };

            midterms = new Question[]
            {
                new Question("Which keyword creates an object from a class?",
                    new string[] { "class", "new", "this", "static" }, "B",
                    "You write it before the constructor call.",
                    "Dog d = new Dog(); creates a Dog object.", 20, "", "Objects & Instantiation"),

                new Question("Make the field encapsulated:\n   ___ int age;",
                    new string[0], "private",
                    "The opposite of public.",
                    "private hides the field from other classes.", 30, "", "Encapsulation"),

                new Question("A special method called automatically when an object is created is a:",
                    new string[] { "Destructor", "Constructor", "Property", "Namespace" }, "B",
                    "Shares the exact same name as the class.",
                    "A constructor initializes a newly created object.", 25, "", "Constructors")
            };

            prefinals = new Question[]
            {
                new Question("How does a class inherit from another in C#?",
                    new string[] { "class Dog extends Animal", "class Dog : Animal",
                                   "class Dog implements Animal", "class Dog inherits Animal" }, "B",
                    "C# uses a single symbol.",
                    "C# uses a colon: class Dog : Animal.", 30, "", "Class Inheritance"),

                new Question("The parent method must allow overriding:\n   public ___ void Speak()",
                    new string[0], "virtual",
                    "It lets child classes change the method.",
                    "virtual in the parent plus override in the child gives polymorphism.", 30, "", "Polymorphism"),

                new Question("Which operator checks if an object is compatible with a given type?",
                    new string[] { "as", "is", "typeof", "sizeof" }, "B",
                    "Reads like English: if (boss ___ Dragon)",
                    "The is operator checks runtime type compatibility.", 30, "", "Type Checking (is)")
            };

            finals = new Question[]
            {
                new Question("Which block always runs, even if an exception happens?",
                    new string[] { "try", "catch", "finally", "throw" }, "C",
                    "It runs last, for cleanup.",
                    "finally runs whether or not an exception occurs.", 30, "", "Exception Handling (try-catch-finally)"),

                new Question("Read a whole file into a string:\n   string text = File.___(path);",
                    new string[0], "ReadAllText",
                    "Read + All + Text.",
                    "File.ReadAllText(path) comes from System.IO.", 40, "", "File Handling (System.IO)"),

                new Question("Safely combine folder and file names into one path:\n   Path.___(folder, file);",
                    new string[0], "Combine",
                    "Used in FileManager to build FolderPath.",
                    "Path.Combine joins path segments with the right directory separator.", 35, "", "Path Manipulation (Path.Combine)")
            };
        }

        if (randomize)
        {
            prelims = PickRandomQuestions(prelims, 3);
            midterms = PickRandomQuestions(midterms, 2);
            prefinals = PickRandomQuestions(prefinals, 2);
            finals = PickRandomQuestions(finals, 2);
        }

        string golemArt = @"      [=======]
      | X   X |
      |  ___  |
      [=======]";

        string wraithArt = @"        .-~-.
       / o o \
       \  ~  /
        ~~~~~";

        string dragonArt = @"        /\___/\
       ( @   @ )~~~
        \  v  /";

        string overlordArt = @"      \|/ _____ \|/
       | |  !  | |
       |_|_____|_|";

        Boss[] bosses = new Boss[]
        {
            new Boss("Jodoberto (Prelims)", golemArt, prelims,
                "Welcome to Prelims, freshman! Let's see if you even know where the semicolon goes.",
                new string[] { "AGAY", "HUWAW", "WATTA NAYS" },
                new string[] { "Pataka raman ka du!", "Bruh....", "Ngek", "Nuh uh!", "Patay ari rani kutob ba hahahha" },
                "Pagtuon didto brah, bawi nalang midterms !! haha",
                "YOU ARE A PANTASTIC CODER!"),

            new Boss("Ayong Carlos Reference Wraith (Midterms)", wraithArt, midterms,
                "NullReferenceException awaits you in the shadows of Midterms...",
                new string[] { "AUGHH", "AGOROY" },
                new string[] { "Pastilan, taka lang haha!", "Tuon sata dong...", "Agoyy.... quit lang sa dong, pagreview sa ngadto kaw!", "Ohahay!!" },
                "Nice try dong, bawi nlng grado finals hahaha!",
                "MAYUHA TAA!"),

            new Boss("Sinthia (Pre-Finals)", dragonArt, prefinals,
                "Only true OOP masters survive my Pre-Finals flames!",
                new string[] { "OUCH!", "ARAY!" },
                new string[] { "Agorooy !!", "Aysus wamani tuon tuon ba, sige raman nig selpon!", "Pagtuon sa kaw", "RESULTA NA!!" },
                "SOS IHO! SIGE PAG RUBLAKS!!",
                "EDI IKAW NA"),

            new Boss("Jerson (Finals)", overlordArt, finals,
                "I am the final gatekeeper of your grade. Handle my exceptions—if you can!",
                new string[] { "HUWAW!", "Kabaw lage ka ato....", "OKAY!" },
                new string[] { "Toingkss!", "Wop op op" },
                "Wala na, pinish na!! hahaha BETTER LUCK NEXT LIFE DONG !!",
                "EDI CONGRATSZ TIKNOY ! CONGRALESHONS !!!")
        };

        return bosses;
    }
}