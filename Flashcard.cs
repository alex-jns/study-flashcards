namespace StudyFlashcards
{
    /// <summary>
    /// Represents the enum for the three difficulty levels of flashcards.
    /// </summary>
    internal enum Difficulty { Easy, Medium, Hard };

    /// <summary>
    /// Represents a flashcard with a prompt, an answer, and an associated difficulty level.
    /// </summary>
    interface IFlashcard
    {
        /// <summary>
        /// Represents the prompt or question on the flashcard.
        /// </summary>
        string Prompt { get; }

        /// <summary>
        /// Represents the answer or solution on the flashcard.
        /// </summary>
        string Answer { get; }

        /// <summary>
        /// Represents the difficulty level of the flashcard.
        /// </summary>
        Difficulty Difficulty { get; }
    }

    /// <summary>
    /// Represents a flashcard containing a prompt, an answer, and a difficulty level.
    /// </summary>
    internal class Flashcard : IFlashcard
    {
        /// <summary>
        /// Implemented from IFlashcard: Represents the prompt or question on the flashcard.
        /// </summary>
        public string Prompt { get; }

        /// <summary>
        /// Implemented from IFlashcard: Represents the answer or solution on the flashcard.
        /// </summary>
        public string Answer { get; }

        /// <summary>
        /// Implemented from IFlashcard: Represents the difficulty level of the flashcard.
        /// </summary>
        public Difficulty Difficulty { get; }

        /// <summary>
        /// Constructor to create a new flashcard with the specified prompt, answer, and difficulty.
        /// </summary>
        /// <param name="prompt">Reppresents the prompt or question on the flashcard.</param>
        /// <param name="answer">Represents the answer or solution on the flashcard.</param>
        /// <param name="difficulty">Represents the difficulty level of the flashcard.</param>
        public Flashcard(string prompt, string answer, Difficulty difficulty)
        {
            Prompt = prompt;
            Answer = answer;
            Difficulty = difficulty;
        }

        /// <summary>
        /// Imports a list of flashcards from a user-specified file.
        /// </summary>
        /// <returns>A list of <see cref="Flashcard"/> objects representing the valid flashcards parsed from the file.</returns>
        public static List<IFlashcard> ImportFlashcards()
        {

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Importing flashcard(s)...");
            
            string filePath = PromptUserForFile();
            List<IFlashcard> flashcards = new List<IFlashcard>();

            if (string.IsNullOrEmpty(filePath))
            {
                Console.WriteLine("File path is null or empty.");
                return flashcards;
            }

            string[] lines = File.ReadAllLines(filePath);
            int lineNumber = 0;

            while (lineNumber < lines.Length)
            {
                if (string.IsNullOrWhiteSpace(lines[lineNumber])) // Skip empty lines between cards
                {
                    lineNumber++;
                    continue;
                }

                string prompt = lines[lineNumber++].Trim(); // Read line 1, which should be the prompt (will not be white space due to if check above)

                string answer = lines[lineNumber++].Trim(); // Read line 2, which should be the answer

                if (string.IsNullOrWhiteSpace(answer))
                {
                    Console.WriteLine($"Warning: Missing answer for prompt '{prompt}'. Skipping card.");
                    lineNumber += 2; // Skip the next two lines (difficulty and terminator)
                    continue;
                }

                string difficultyText = lines[lineNumber++].Trim(); // Read line 3, which should be the difficulty

                Difficulty difficultyValue; // Set up the enum variable

                if (!Enum.TryParse(difficultyText, true, out difficultyValue)) // Case-insensitive parsing, returns true if successful
                {
                    Console.WriteLine($"Warning: Invalid difficulty '{difficultyText}'. Skipping card."); // We won't know if the card is invalid until at least line 3
                    lineNumber++; // Skip the next line (terminator)
                    continue;
                }

                string terminator = lines[lineNumber++].Trim(); // Read line 4, which should be the terminator

                if (terminator != ";")
                {
                    Console.WriteLine($"Warning: Expected ';' found '{terminator}'. Skipping card.");
                    continue;
                }

                flashcards.Add(new Flashcard(prompt, answer, difficultyValue)); // Add the valid card to the list
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Imported {flashcards.Count} flashcard(s).\n");

            return flashcards; // Return the list of flashcards
        }

        /// <summary>
        /// Prompts the user to select a file using a file dialog.
        /// </summary>
        /// <returns>The full path of the selected file if the user confirms the selection; otherwise, <see langword="null"/>.</returns>
        static string PromptUserForFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a file",
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*" // Filter for text files and all files
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                return openFileDialog.FileName; // return the selected file path (not file contents)
            }

            return null;
        }
    }
}
