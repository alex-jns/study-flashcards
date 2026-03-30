namespace StudyFlashcards
{
    /// <summary>
    /// Used for deserializing saved data from JSON files (loading).
    /// This was the best way I could find to get around the limitation of static properties not being directly de-serializable(?).
    /// </summary>
    internal class SaveInstance
    {
        public bool ReviewModeOn { get; set; }
        public int ExperiencePoints { get; set; }
        public int Level { get; set; }
    }

    /// <summary>
    /// This class manages the saving and loading of application settings and user progress.
    /// Also handles experience points and leveling mechanics.
    /// </summary>
    internal class SaveData
    {
        /// <summary>
        /// Enables or disables review mode, where incorrect questions are repeated until answered correctly.
        /// </summary>
        public static bool ReviewModeOn { get; set; } = true;

        /// <summary>
        /// Represents the user's current experience points.
        /// </summary>
        public static int ExperiencePoints { get; set; } = 0;

        /// <summary>
        /// Represents the user's current level.
        /// </summary>
        public static int Level { get; set; } = 1;

        /// <summary>
        /// Represents the experience points required to reach the next level. Curve is Level * 2 + 10.
        /// </summary>
        public static int ExpToNextLevel => Level * 4 + 10;

        public static void LevelUp()
        {
            while (ExperiencePoints > ExpToNextLevel)
            {
                ExperiencePoints -= ExpToNextLevel;
                Level++;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nCongratulations! You've leveled up to Level {Level}!");
                Console.WriteLine($"Current EXP: {ExperiencePoints}");
                Console.WriteLine($"EXP to reach Level {Level + 1}: {ExpToNextLevel}");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Opens a save file dialog to save current settings to a JSON file.
        /// Serializes the current settings into JSON format and writes it to the selected file.
        /// </summary>
        public static void SaveProgress()
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JSON Files (*.json)|*.json";
                saveDialog.Title = "Save";
                saveDialog.FileName = "save.json";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var data = new SaveInstance();
                    data.ReviewModeOn = ReviewModeOn;
                    data.ExperiencePoints = ExperiencePoints;
                    data.Level = Level;
                    var options = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                    string json = System.Text.Json.JsonSerializer.Serialize(data, options);

                    File.WriteAllText(saveDialog.FileName, json);
                    Console.WriteLine("\nSaved successfully!");
                }
            }
        }

        /// <summary>
        /// Opens a file dialog to load saved settings from a JSON file.
        /// Deserializes the JSON content into a SaveInstance object and updates the static properties accordingly.
        /// </summary>
        public static void LoadProgress()
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "JSON Files (*.json)|*.json";
                openDialog.Title = "Load";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(openDialog.FileName);
                        SaveInstance? data = System.Text.Json.JsonSerializer.Deserialize<SaveInstance>(json);

                        if (data is null)
                        {
                            Console.WriteLine("\nSave file was empty or invalid.");
                            return;
                        }

                        ReviewModeOn = data.ReviewModeOn;
                        ExperiencePoints = data.ExperiencePoints;
                        Level = data.Level;

                        Console.WriteLine("\nLoaded successfully!");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"Welcome back! You are Level {SaveData.Level} ({SaveData.ExperiencePoints}/{SaveData.ExpToNextLevel})");
                        Console.ForegroundColor = ConsoleColor.White;

                        LevelUp(); // Ensure Experience/Level consistency if needed
                    }
                    catch (System.Text.Json.JsonException jex)
                    {
                        Console.WriteLine($"\nInvalid JSON: {jex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\nFailed to load settings: {ex.Message}");
                    }
                }
            }
        }
    }
}
