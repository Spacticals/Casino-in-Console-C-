using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace Casino
{

    internal class CasinoConsole
    {
        static void Main(string[] args)
        {
            //Buttons
            string[] _buttonsMenu = new string[] { "1: Start", "2: Exite", "Balance:", "3: Settings", "4: DataSave" };
            string[] _buttonsCasino = new string[] { "Bet", "1: Exite" };
            string[] _buttonsSettings = new string[] { "1: Themes", "2: Exite" };
            string[] _buttonsDataSave = new string[] { "1: DeleteSave", "2: Exite" };

            //Start settings
            int balance = 1000;
            bool inSession = true;
            ConsoleColor color = ConsoleColor.White;
            Random random = new Random();

            string[] informationsGlobal = new string[] { balance.ToString(), color.ToString() };

            //DataSave
            string fileName = "DataSave.txt";

            while (inSession)
            {

                Console.WriteLine(informationsGlobal);
                if (File.Exists(fileName))
                {
                    UploadSave(fileName, informationsGlobal);

                    balance = int.Parse(informationsGlobal[0]);
                    color = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), informationsGlobal[1]);

                }
                else
                {
                    informationsGlobal[0] = balance.ToString();
                    informationsGlobal[1] = color.ToString();

                    SaveInFile(fileName, informationsGlobal);
                }

                Console.ForegroundColor = color;

                OutputApplicationsMenu(_buttonsMenu, balance);

                int actionNum = 0;

                bool action = int.TryParse(Console.ReadLine(), out actionNum);
                if (!action)
                {
                    Error(1);
                    continue;
                }

                switch (actionNum)
                {
                    case 1:
                        OutputApplicationsCasino(_buttonsCasino);
                        Casino(ref balance, random);
                        break;

                    case 2:
                        inSession = false;
                        break;

                    case 3:
                        OutputApplicationsSettings(_buttonsSettings);
                        Settings(ref color);
                        break;

                    case 4:
                        OutputApplicationsDataSave(_buttonsDataSave);
                        DataSave(fileName);
                        break;
                }

                informationsGlobal[0] = balance.ToString();
                informationsGlobal[1] = color.ToString();
                SaveInFile(fileName, informationsGlobal);
            }
        }

        //Applications
        static void OutputApplicationsMenu(string[] buttons, int balance)
        {
            Console.Clear();

            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t\t      _MENU_\t\t\t|");
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t{0, -10}\t|\t{1}\t|", buttons[0], buttons[1]);
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t\t{0} {1, -10}\t\t|", buttons[2], balance);
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t{0, -10}\t|\t{1}\t|", buttons[3], buttons[4]);
            OutputApplicationsLineTableX2();
        }

        //ApplicationCasino
        static void OutputApplicationsCasino(string[] buttons)
        {
            Console.Clear();
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t_CASINO_\t|\t{0}\t|", buttons[1]);
            OutputApplicationsLineTableX2();
            Console.WriteLine("{0} (When you place your bet, the game starts): ", buttons[0]);
        }

        static void OutputApplicationsGame(int winPrice, int bet, string slots)
        {
            Console.Clear();


            Random random = new Random();

            for (int i = 0; i < 5; i++)
            {
                OutputApplicationsLineTableX2();
                Console.WriteLine("|\t\t _CASINO ROULETT_\t\t|");
                OutputApplicationsLineTableX2();
                Console.WriteLine("|\t{0}\t|\t{1}\t|\t{1}\t|", slots[random.Next(slots.Length)], slots[random.Next(slots.Length)], slots[random.Next(slots.Length)]);
                OutputApplicationsLineTableX2();
                Console.WriteLine("|\tBet: {0, -10}\t|\tWin: ???\t|", bet);
                OutputApplicationsLineTableX2();
                Thread.Sleep(2000);
                Console.Clear();
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;

            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t\t _CASINO ROULETTE_\t\t|");
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t{0}\t|\t{1}\t|\t{1}\t|", slots[0], slots[1], slots[2]);
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\tBet: {0, -10}\t|\tWin: {1}\t|", bet, winPrice);
            OutputApplicationsLineTableX2();
            Console.WriteLine("(Press any button to continue)");

            Thread.Sleep(1000);
            Console.ReadKey();
        }

        //ApplicationSettings
        static void OutputApplicationsSettings(string[] buttons)
        {
            Console.Clear();

            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t\t    _Settings_\t\t\t|");
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t{0, -10}\t|\t{1}\t|", buttons[0], buttons[1]);
            OutputApplicationsLineTableX2();
        }

        //ApplicationDataSave
        static void OutputApplicationsDataSave(string[] buttons)
        {
            Console.Clear();

            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t\t    _DATASAVE_\t\t\t|");
            OutputApplicationsLineTableX2();
            Console.WriteLine("|\t{0, -10}\t|\t{1}\t|", buttons[0], buttons[1]);
            OutputApplicationsLineTableX2();
        }

        static void OutputApplicationsSettingsThemes(string[] colors)
        {
            Console.Clear();

            OutputApplicationsLineTableX1();
            Console.WriteLine("|\t_THEMES_\t|");
            OutputApplicationsLineTableX1();
            Console.WriteLine(
                "|\t{0, -10}\t|" +
                "\n|\t{1}\t\t|" +
                "\n|\t{2}\t|" +
                "\n|\t{3}\t\t|" +
                "\n|\t{4}\t\t|", colors[0], colors[1], colors[2], colors[3], colors[4]);
            OutputApplicationsLineTableX1();
            Console.WriteLine("|Choose a color:");
        }

        //ApplicationEaser
        static void OutputApplicationsLineTableX1()
            => Console.WriteLine("+-----------------------+");
        static void OutputApplicationsLineTableX2()
            => Console.WriteLine("+-----------------------------------------------+");

        //Settings
        static void Settings(ref ConsoleColor color)
        {
            var colors = new string[] { "1: White", "2: Blue", "3: Magenta", "4: Cyan", "5: Gray" };

            int actionNum = 0;

            bool action = int.TryParse(Console.ReadLine(), out actionNum);
            if (!action)
            {
                Error(1);
                return;
            }

            switch (actionNum)
            {
                case 1:
                    OutputApplicationsSettingsThemes(colors);
                    color = SelectColor();
                    break;

                case 2:
                    return;
            }
        }

        static ConsoleColor SelectColor()
        {
            int colorNum = 0;

            bool action = int.TryParse(Console.ReadLine(), out colorNum);
            if (!action)
            {
                Error(1);
                return ConsoleColor.White;
            }

            switch (colorNum)
            {
                case 1:
                    return ConsoleColor.White;

                case 2:
                    return ConsoleColor.Blue;

                case 3:
                    return ConsoleColor.Magenta;

                case 4:
                    return ConsoleColor.Cyan;

                case 5:
                    return ConsoleColor.Gray;

                default:
                    Error(2);
                    return ConsoleColor.White;
            }
        }

        //DataSave
        static void DataSave(string fileName)
        {

            int actionNum = 0;

            bool action = int.TryParse(Console.ReadLine(), out actionNum);
            if (!action)
            {
                Error(1);
                return;
            }

            switch (actionNum)
            {
                case 1:
                    DeleteSave(fileName);
                    break;

                case 2:
                    return;
            }

        }

        static void DeleteSave(string fileName)
        {
            File.Delete(fileName);
            Console.WriteLine("Re-enter the game");
            Environment.Exit(0);
        }

        static void SaveInFile(string fileName, string[] informations)
        {
            File.WriteAllLines(fileName, informations);
        }

        static void UploadSave(string fileName, string[] globalInformation)
        {
            var informations = File.ReadLines(fileName).ToArray();

            for (int i = 0; i < informations.Length; i++)
                globalInformation[i] = informations[i];
        }

        //Casino
        static void Casino(ref int balance, Random random)
        {
            int betCount = 0;

            bool bet = int.TryParse(Console.ReadLine(), out betCount);
            if (!bet)
            {
                Error(1);
                return;
            }

            if (betCount == 1)
                return;
            if (betCount > balance)
            {
                Error(3);
                return;
            }

            balance -= betCount;
            balance += RandomWins(betCount, random);
        }

        static int RandomWins(int bet, Random random)
        {
            int winPrice = 0;

            int bonusX3 = 250;
            int bonusX2 = 250;

            string slots = "@#$";
            Dictionary<Char, int> combinations = CombinationSelecte(slots);

            char randomChar1 = slots[random.Next(slots.Length)];
            char randomChar2 = slots[random.Next(slots.Length)];
            char randomChar3 = slots[random.Next(slots.Length)];

            string results = randomChar1.ToString() + randomChar2.ToString() + randomChar3.ToString();
            switch (results)
            {
                case "@@@":
                    winPrice = combinations[results[0]] * 3 * bet + bonusX3;
                    break;
                case "###":
                    winPrice = combinations[results[0]] * 3 * bet + bonusX3;
                    break;
                case "$$$":
                    winPrice = combinations[results[0]] * 3 * bet + bonusX3;
                    break;
            }

            if (randomChar1 == randomChar2 && randomChar1 != randomChar3)
                winPrice = combinations[results[0]] * 2 * bet + bonusX2;
            else if (randomChar2 == randomChar3 && randomChar1 != randomChar3)
                winPrice = combinations[results[1]] * 2 * bet + bonusX2;
            else if (randomChar3 == randomChar1 && randomChar1 != randomChar2)
                winPrice = combinations[results[1]] * 2 * bet + bonusX2;
            else
                winPrice = (int)Math.Round(bet * 0.2d);

            OutputApplicationsGame(winPrice, bet, slots);

            return winPrice;
        }

        static Dictionary<Char, int> CombinationSelecte(string slots)
        {
            var combinations = new Dictionary<Char, int>();

            var scores = new int[] { 10, 40, 90 };

            if (scores.Length != slots.Length)
                Error(0);


            for (int i = 0; i < scores.Length; i++)
            {
                combinations.Add(slots[i], scores[i]);
            }
            return combinations;
        }

        //Errors
        static void Error(int id)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            switch (id)
            {
                case 0:
                    Console.WriteLine("Points or names are not equal");
                    Environment.Exit(0);
                    break;

                case 1:
                    Console.WriteLine("The input string cannot be a numeric value", Console.ForegroundColor);
                    Console.ReadLine();
                    break;

                case 2:
                    Console.WriteLine("There is no such color", Console.ForegroundColor);
                    Console.ReadLine();
                    break;

                case 3:
                    Console.WriteLine("Insufficient funds", Console.ForegroundColor);
                    Console.ReadLine();
                    break;

                default:
                    Environment.Exit(0);
                    break;
            }
        }
    }
}
