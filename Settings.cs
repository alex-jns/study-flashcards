namespace StudyFlashcards
{
    internal class Settings
    {
        /// <summary>
        /// Displays the settings menu, allowing the user to configure application settings.
        /// </summary>
        public static void SettingsMenu()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nSettings:");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"1. ({(SaveData.ReviewModeOn ? "Enabled" : "Disabled")}) Review Mode - Incorrect questions will be repeated until answered correctly.");
                Console.WriteLine("0. Go back");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("\nSelect a setting: ");
                Console.ForegroundColor = ConsoleColor.Cyan;

                string? choice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(choice))
                {
                    Console.WriteLine("No choice entered. Try again.");
                    continue;
                }

                switch (choice.Trim())
                {
                    case "1":
                        EnableReviewMode();
                        break;
                    case "0":
                        Console.WriteLine(); // For spacing
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        continue;
                }
            }
        }

        /// <summary>
        /// Enters the Save/Load menu, allowing the user to save or load their progress.    
        /// </summary>
        public static void SaveLoadMenu()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nWelcome to Save/Load");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"1. Save");
                Console.WriteLine($"2. Load");
                Console.WriteLine("0. Go back");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("\nSelect a setting: ");
                Console.ForegroundColor = ConsoleColor.Cyan;

                string? choice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(choice))
                {
                    Console.WriteLine("No choice entered. Try again.");
                    continue;
                }

                switch (choice.Trim())
                {
                    case "1":
                        SaveData.SaveProgress();
                        break;
                    case "2":
                        SaveData.LoadProgress();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        continue;
                }
            }
        }

        /// <summary>
        /// Prompts the user to confirm whether to enable review mode and processes their response.
        /// </summary>
        public static void EnableReviewMode()
        {
            while (true)
            {
                Console.Write("\nAre you sure you want to toggle review mode? (Y/N): ");

                string? choice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(choice))
                {
                    Console.WriteLine("No choice entered. Try again.\n");
                    continue;
                }

                if (choice.Trim().ToUpper() == "Y")
                {
                    if (SaveData.ReviewModeOn)
                    {
                        SaveData.ReviewModeOn = false;
                        Console.WriteLine("Review mode toggled off.");
                    }
                    else
                    {
                        SaveData.ReviewModeOn = true;
                        Console.WriteLine("Review mode toggled on.");
                    }

                    return;
                }
                else if (choice.Trim().ToUpper() == "N")
                {
                    Console.WriteLine("Returning to settings.");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.\n");
                    continue;
                }
            }
        }
    }
}
