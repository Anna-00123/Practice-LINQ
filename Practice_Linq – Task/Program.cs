using Newtonsoft.Json;

namespace Practice_Linq___Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"../../../../data/results_2010.json";

            List<FootballGame> games = ReadFromFileJson(path);

            int test_count = games.Count();
            Console.WriteLine($"Test value = {test_count}.");

            Query1(games);
            Query2(games);
            Query3(games);
            Query4(games);
            Query5(games);
            Query6(games);
            Query7(games);
            Query8(games);
            Query9(games);
            Query10(games);
            Query11(games);
            Query12(games);
            Query13(games);
            Query14(games);
            Query15(games);
        }

        static List<FootballGame> ReadFromFileJson(string path)
        {
            var reader = new StreamReader(path);
            string jsondata = reader.ReadToEnd();

            List<FootballGame> games = JsonConvert.DeserializeObject<List<FootballGame>>(jsondata);

            return games;
        }

        static void PrintGame(FootballGame g)
        {
            Console.WriteLine($"{g.Date:dd.MM.yyyy} {g.Home_team} - {g.Away_team}, Score: {g.Home_score} - {g.Away_score}, Country: {g.Country}");
        }

        static void Query1(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Country == "Ukraine" && g.Date.Year == 2012)
                .ToList();

            Console.WriteLine("\n======================== QUERY 1 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query2(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Tournament == "Friendly"
                         && (g.Home_team == "Italy" || g.Away_team == "Italy")
                         && g.Date.Year >= 2020)
                .ToList();

            Console.WriteLine("\n======================== QUERY 2 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query3(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Home_team == "France"
                         && g.Country == "France"
                         && g.Date.Year == 2021
                         && g.Home_score == g.Away_score)
                .ToList();

            Console.WriteLine("\n======================== QUERY 3 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query4(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Country != "Germany"
                         && g.Date.Year >= 2018 && g.Date.Year <= 2020
                         && ((g.Home_team == "Germany" && g.Home_score < g.Away_score)
                          || (g.Away_team == "Germany" && g.Away_score < g.Home_score)))
                .ToList();

            Console.WriteLine("\n======================== QUERY 4 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query5(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro qualification"
                         && (g.City == "Kyiv" || g.City == "Kharkiv")
                         && ((g.Home_team == "Ukraine" && g.Home_score > g.Away_score)
                          || (g.Away_team == "Ukraine" && g.Away_score > g.Home_score)))
                .ToList();

            Console.WriteLine("\n======================== QUERY 5 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query6(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Tournament == "FIFA World Cup")
                .OrderByDescending(g => g.Date)
                .Take(8)
                .ToList();

            Console.WriteLine("\n======================== QUERY 6 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query7(List<FootballGame> games)
        {
            FootballGame? g = games
                .Where(x => x.Date.Year == 2023)
                .OrderBy(x => x.Date)
                .FirstOrDefault(x => (x.Home_team == "Ukraine" && x.Home_score > x.Away_score)
                                  || (x.Away_team == "Ukraine" && x.Away_score > x.Home_score));

            Console.WriteLine("\n======================== QUERY 7 ========================");

            if (g != null)
                PrintGame(g);
            else
                Console.WriteLine("Матч не знайдено.");
        }

        static void Query8(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Euro"
                         && g.Date.Year == 2012
                         && g.Country == "Ukraine")
                .Select(g => new
                {
                    MatchYear = g.Date.Year,
                    Team1 = g.Home_team,
                    Team2 = g.Away_team,
                    Goals = g.Home_score + g.Away_score
                })
                .ToList();

            Console.WriteLine("\n======================== QUERY 8 ========================");

            foreach (var m in selectedGames)
                Console.WriteLine($"{m.MatchYear} {m.Team1} - {m.Team2}, Goals: {m.Goals}");
        }

        static void Query9(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Tournament == "UEFA Nations League" && g.Date.Year == 2023)
                .Select(g => new
                {
                    MatchYear = g.Date.Year,
                    Game = $"{g.Home_team}-{g.Away_team}",
                    Result = g.Home_score > g.Away_score ? "Win"
                           : g.Home_score < g.Away_score ? "Loss"
                           : "Draw"
                })
                .ToList();

            Console.WriteLine("\n======================== QUERY 9 ========================");

            foreach (var m in selectedGames)
                Console.WriteLine($"{m.MatchYear} {m.Game}, Result for team1: {m.Result}");
        }

        static void Query10(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Tournament == "Gold Cup"
                         && g.Date.Year == 2023
                         && g.Date.Month == 7)
                .Skip(4)
                .Take(6)
                .ToList();

            Console.WriteLine("\n======================== QUERY 10 ========================");

            foreach (var g in selectedGames)
                PrintGame(g);
        }

        static void Query11(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Date.Year == 2020)
                .Select(g => g.Country)
                .Distinct()
                .OrderBy(c => c)
                .Take(10)
                .ToList();

            Console.WriteLine("\n======================== QUERY 11 ========================");

            foreach (var country in selectedGames)
                Console.WriteLine(country);
        }

        static void Query12(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Date.Year >= 2022)
                .GroupBy(g => g.Tournament)
                .Select(gr => new
                {
                    Tournament = gr.Key,
                    Count = gr.Count()
                })
                .Where(t => t.Count > 200)
                .OrderByDescending(t => t.Count)
                .ToList();

            Console.WriteLine("\n======================== QUERY 12 ========================");

            foreach (var t in selectedGames)
                Console.WriteLine($"{t.Tournament} - {t.Count}");
        }

        static void Query13(List<FootballGame> games)
        {
            var selectedGames = games
                .Where(g => g.Neutral)
                .GroupBy(g => g.Country)
                .Select(gr => new
                {
                    Country = gr.Key,
                    Count = gr.Count()
                })
                .OrderByDescending(c => c.Count)
                .Take(3)
                .ToList();

            Console.WriteLine("\n======================== QUERY 13 ========================");

            foreach (var c in selectedGames)
                Console.WriteLine($"{c.Country} - {c.Count}");
        }

        static void Query14(List<FootballGame> games)
        {
            var selectedGames = games
                .GroupBy(g => g.Tournament)
                .Select(gr => new
                {
                    Tournament = gr.Key,
                    AvgGoals = gr.Average(g => g.Home_score + g.Away_score)
                })
                .OrderByDescending(t => t.AvgGoals)
                .Take(5)
                .ToList();

            Console.WriteLine("\n======================== QUERY 14 ========================");

            foreach (var t in selectedGames)
                Console.WriteLine($"{t.Tournament} - {t.AvgGoals:F2}");
        }

        static void Query15(List<FootballGame> games)
        {
            var selectedGames = games
                .Select(g => g.Home_team)
                .Concat(games.Select(g => g.Away_team))
                .GroupBy(team => team)
                .Select(gr => new
                {
                    Team = gr.Key,
                    Count = gr.Count()
                })
                .Where(t => t.Count == 1)
                .OrderBy(t => t.Team)
                .ToList();

            Console.WriteLine("\n======================== QUERY 15 ========================");

            foreach (var t in selectedGames)
                Console.WriteLine($"{t.Team} - {t.Count}");
        }
    }
}