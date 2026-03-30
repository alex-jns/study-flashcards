using System.Diagnostics;
using System.Text;

namespace StudyFlashcards
{
    /// <summary>
    /// Allows user to select different flashcard study modes.
    /// </summary>
    internal class ModeSelect
    {
        /// <summary>
        /// Displays a menu for selecting a flashcard study mode and executes the selected mode.
        /// </summary>
        public static void SelectMode()
        {
            var cards = Flashcard.ImportFlashcards();

            while (cards == null || cards.Count == 0) // Ensure at least one flashcard is imported
            {
                Console.WriteLine("No flashcards imported. Please import at least one flashcard to continue.\n");
                cards = Flashcard.ImportFlashcards();
            }

            bool gameLoop = true;

            while (gameLoop) // Start game loop
            {
                Console.ForegroundColor = ConsoleColor.White;

                // ASCII art created with help from https://patorjk.com/
                Console.WriteLine(@"          _____                    _____            _____                    _____                    _____          ");
                Console.WriteLine(@"         /\    \                  /\    \          /\    \                  /\    \                  /\    \         ");
                Console.WriteLine(@"        /::\    \                /::\____\        /::\    \                /::\    \                /::\____\        ");
                Console.WriteLine(@"       /::::\    \              /:::/    /       /::::\    \              /::::\    \              /:::/    /        ");
                Console.WriteLine(@"      /::::::\    \            /:::/    /       /::::::\    \            /::::::\    \            /:::/    /         ");
                Console.WriteLine(@"     /:::/\:::\    \          /:::/    /       /:::/\:::\    \          /:::/\:::\    \          /:::/    /          ");
                Console.WriteLine(@"    /:::/__\:::\    \        /:::/    /       /:::/__\:::\    \        /:::/__\:::\    \        /:::/____/           ");
                Console.WriteLine(@"   /::::\   \:::\    \      /:::/    /       /::::\   \:::\    \       \:::\   \:::\    \      /::::\    \           ");
                Console.WriteLine(@"  /::::::\   \:::\    \    /:::/    /       /::::::\   \:::\    \    ___\:::\   \:::\    \    /::::::\    \   _____  ");
                Console.WriteLine(@" /:::/\:::\   \:::\    \  /:::/    /       /:::/\:::\   \:::\    \  /\   \:::\   \:::\    \  /:::/\:::\    \ /\    \ ");
                Console.WriteLine(@"/:::/  \:::\   \:::\____\/:::/____/       /:::/  \:::\   \:::\____\/::\   \:::\   \:::\____\/:::/  \:::\    /::\____\");
                Console.WriteLine(@"\::/    \:::\   \::/    /\:::\    \       \::/    \:::\  /:::/    /\:::\   \:::\   \::/    /\::/    \:::\  /:::/    /");
                Console.WriteLine(@" \/____/ \:::\   \/____/  \:::\    \       \/____/ \:::\/:::/    /  \:::\   \:::\   \/____/  \/____/ \:::\/:::/    / ");
                Console.WriteLine(@"          \:::\    \       \:::\    \               \::::::/    /    \:::\   \:::\    \               \::::::/    /  ");
                Console.WriteLine(@"           \:::\____\       \:::\    \               \::::/    /      \:::\   \:::\____\               \::::/    /   ");
                Console.WriteLine(@"            \::/    /        \:::\    \              /:::/    /        \:::\  /:::/    /               /:::/    /    ");
                Console.WriteLine(@"             \/____/          \:::\    \            /:::/    /          \:::\/:::/    /               /:::/    /     ");
                Console.WriteLine(@"                               \:::\    \          /:::/    /            \::::::/    /               /:::/    /      ");
                Console.WriteLine(@"                                \:::\____\        /:::/    /              \::::/    /               /:::/    /       ");
                Console.WriteLine(@"                                 \::/    /        \::/    /                \::/    /                \::/    /        ");
                Console.WriteLine(@"                                  \/____/          \/____/                  \/____/                  \/____/         ");

                Console.WriteLine("\n\nWelcome to Flash C#!");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"You are Level {SaveData.Level} ({SaveData.ExperiencePoints}/{SaveData.ExpToNextLevel})");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Queue mode");
                Console.WriteLine("2. Stack mode");
                Console.WriteLine("3. Priority round-robin mode");
                Console.WriteLine("4. List random mode");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-----------------------------------");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("8. Import cards");
                Console.WriteLine("9. Save/Load");
                Console.WriteLine("0. Settings");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("\nSelect a mode: ");
                Console.ForegroundColor = ConsoleColor.Cyan;

                string? choice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(choice))
                {
                    Console.WriteLine("No choice entered. Try again.\n");
                    break;
                }

                Console.ForegroundColor = ConsoleColor.White;

                switch (choice.Trim())
                {
                    case "1":
                        QueueMode(cards);
                        break;
                    case "2":
                        StackMode(cards);
                        break;
                    case "3":
                        PriorityRoundRobinMode(cards);
                        break;
                    case "4":
                        ListRandomMode(cards);
                        break;
                    case "8":
                        Console.WriteLine(); // For spacing
                        cards = Flashcard.ImportFlashcards();
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        Console.ForegroundColor = ConsoleColor.White;
                        continue;
                    case "9":
                        Settings.SaveLoadMenu();
                        continue;
                    case "0":
                        Settings.SettingsMenu();
                        continue;
                    default:
                        Console.WriteLine("Invalid choice. Try again.\n");
                        Console.Write("Press any key to continue...");
                        Console.ReadKey();
                        continue;
                }

                gameLoop = ContinuePrompt();
            }

            Console.Write("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// After completing a study mode, the user is prompted to decide whether to continue or exit the program.
        /// If they choose to exit, they are given the option to save their progress.
        /// </summary>
        /// <returns>A bool determining whether or not to continue the main game loop.</returns>
        public static bool ContinuePrompt()
        {
            bool willContinue = true;

            while (willContinue)
            {
                bool willSave = true;
                Console.Write("Would you like to continue? (Y/N): ");
                string? continueChoice = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(continueChoice) && continueChoice.Trim().ToUpper() == "N")
                {
                    while (willSave)
                    {
                        Console.Write("Would you like to save your progress? (Y/N): ");
                        string? saveChoice = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(saveChoice) && saveChoice.Trim().ToUpper() == "N")
                        {
                            willSave = false;
                            Console.WriteLine("\nExiting the program. Goodbye!");
                            return false;
                        }
                        else if (!string.IsNullOrWhiteSpace(saveChoice) && saveChoice.Trim().ToUpper() == "Y")
                        {
                            SaveData.SaveProgress(); // Save progress before exiting
                            Console.WriteLine("\nExiting the program. Goodbye!");
                            return false;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice. Try again.\n");
                            continue;
                        }
                    }
                }
                else if (!string.IsNullOrWhiteSpace(continueChoice) && continueChoice.Trim().ToUpper() == "Y")
                {
                    Console.WriteLine(); // For spacing
                    willContinue = false;
                    return true;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.\n");
                    continue;
                }
            }

            return true; // Should not reach here, but all code paths must return a value
        }

        /// <summary>
        /// Processes a collection of flashcards in a queue-based review mode.
        /// </summary>
        /// <param name="cards">A list of flashcards to be reviewed. Each flashcard must implement the <see cref="IFlashcard"/> interface.</param>
        public static void QueueMode(List<IFlashcard> cards)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Queue mode selected.");
            Console.ForegroundColor = ConsoleColor.White;

            Queue<IFlashcard> flashcardQueue = PopulateQueue(cards);        // Main flashcard queue
            Queue<IFlashcard> incorrectQueue = new Queue<IFlashcard>();     // Queue for incorrect answers
            Queue<IFlashcard> summaryOrder = new Queue<IFlashcard>();       // Queue to track the order of reviewed cards for summary

            int reviewed = 0;   // Total number of reviewed cards
            int correct = 0;    // Total number of correct answers
            int incorrect = 0;  // Total number of incorrect answers

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // First pass through the main flashcard queue
            foreach (var card in flashcardQueue)
            {
                reviewed++;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nQuestion #{reviewed} ({card.Difficulty}): {card.Prompt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("The answer is: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string? userAnswer = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (string.IsNullOrWhiteSpace(userAnswer) || userAnswer.Trim().ToUpper() != card.Answer.ToUpper())
                {
                    incorrect++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Incorrect. The correct answer is: {card.Answer}");
                    Console.ForegroundColor = ConsoleColor.White;
                    if (SaveData.ReviewModeOn) { incorrectQueue.Enqueue(card); } // Add to review queue if review mode is on
                }
                else
                {
                    correct++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    switch (card.Difficulty)
                    {
                        case Difficulty.Easy:
                            Console.WriteLine("Correct! You gained +5 EXP!");
                            SaveData.ExperiencePoints += 5;
                            break;
                        case Difficulty.Medium:
                            Console.WriteLine("Correct! You gained +10 EXP!");
                            SaveData.ExperiencePoints += 10;
                            break;
                        case Difficulty.Hard:
                            Console.WriteLine("Correct! You gained +15 EXP!");
                            SaveData.ExperiencePoints += 15;
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }

                summaryOrder.Enqueue(card); // Keep track of the order for summary
            }

            // Review pass for incorrect answers if review mode is enabled
            while (incorrectQueue.Count > 0)
            {
                var card = incorrectQueue.Dequeue();
                reviewed++;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n(Review) Question #{reviewed} ({card.Difficulty}): {card.Prompt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("The answer is: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string? userAnswer = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (string.IsNullOrWhiteSpace(userAnswer) || userAnswer.Trim().ToUpper() != card.Answer.ToUpper())
                {
                    incorrect++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Incorrect again. The correct answer is: {card.Answer}");
                    Console.ForegroundColor = ConsoleColor.White;
                    incorrectQueue.Enqueue(card);
                }
                else
                {
                    correct++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    switch (card.Difficulty)
                    {
                        case Difficulty.Easy:
                            Console.WriteLine("Correct! You gained +5 EXP!");
                            SaveData.ExperiencePoints += 5;
                            break;
                        case Difficulty.Medium:
                            Console.WriteLine("Correct! You gained +10 EXP!");
                            SaveData.ExperiencePoints += 10;
                            break;
                        case Difficulty.Hard:
                            Console.WriteLine("Correct! You gained +15 EXP!");
                            SaveData.ExperiencePoints += 15;
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }

                summaryOrder.Enqueue(card); // Keep track of the order for summary
            }

            PrintSummary(summaryOrder, stopwatch, reviewed, correct, incorrect);
        }

        /// <summary>
        /// Converts a list of flashcards into a queue of flashcards.
        /// </summary>
        /// <param name="cards">The list of flashcards to populate the queue with.</param>
        /// <returns>A queue containing the flashcards from the provided list, in the same order.</returns>
        public static Queue<IFlashcard> PopulateQueue(List<IFlashcard> cards)
        {
            Queue<IFlashcard> queue = new Queue<IFlashcard>();

            foreach (var card in cards)
            {
                queue.Enqueue(card);
            }

            return queue;
        }

        /// <summary>
        /// Runs the flashcard review session in "stack mode," where the user is prompted with each card in the provided stack and asked to provide an answer.
        /// </summary>
        /// <param name="cards">A list of flashcards to be reviewed. Each flashcard contains a prompt and an answer.</param>
        public static void StackMode(List<IFlashcard> cards)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Stack mode selected.");
            Console.ForegroundColor = ConsoleColor.White;

            var flashcardStack = PopulateStack(cards);
            Stack<IFlashcard> incorrectStack = new Stack<IFlashcard>();
            Queue<IFlashcard> summaryOrder = new Queue<IFlashcard>();

            int reviewed = 0;
            int correct = 0;
            int incorrect = 0;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            foreach (var card in flashcardStack)
            {
                reviewed++;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nQuestion #{reviewed} ({card.Difficulty}): {card.Prompt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("The answer is: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string? userAnswer = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (string.IsNullOrWhiteSpace(userAnswer) || userAnswer.Trim().ToUpper() != card.Answer.ToUpper())
                {
                    incorrect++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Incorrect. The correct answer is: {card.Answer}");
                    Console.ForegroundColor = ConsoleColor.White;
                    if (SaveData.ReviewModeOn) { incorrectStack.Push(card); } // Add to review stack if review mode is on
                }
                else
                {
                    correct++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    switch (card.Difficulty)
                    {
                        case Difficulty.Easy:
                            Console.WriteLine("Correct! You gained +5 EXP!");
                            SaveData.ExperiencePoints += 5;
                            break;
                        case Difficulty.Medium:
                            Console.WriteLine("Correct! You gained +10 EXP!");
                            SaveData.ExperiencePoints += 10;
                            break;
                        case Difficulty.Hard:
                            Console.WriteLine("Correct! You gained +15 EXP!");
                            SaveData.ExperiencePoints += 15;
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }

                summaryOrder.Enqueue(card); // Keep track of the order for summary
            }

            // Review pass for incorrect answers if review mode is enabled
            // Because of the LIFO nature of stacks, you must answer a question correctly to remove it from the stack
            while (incorrectStack.Count > 0)
            {
                var card = incorrectStack.Pop();
                reviewed++;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n(Review) Question #{reviewed} ({card.Difficulty}): {card.Prompt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("The answer is: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string? userAnswer = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (string.IsNullOrWhiteSpace(userAnswer) || userAnswer.Trim().ToUpper() != card.Answer.ToUpper())
                {
                    incorrect++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Incorrect again. The correct answer is: {card.Answer}");
                    Console.ForegroundColor = ConsoleColor.White;
                    incorrectStack.Push(card);
                }
                else
                {
                    correct++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    switch (card.Difficulty)
                    {
                        case Difficulty.Easy:
                            Console.WriteLine("Correct! You gained +5 EXP!");
                            SaveData.ExperiencePoints += 5;
                            break;
                        case Difficulty.Medium:
                            Console.WriteLine("Correct! You gained +10 EXP!");
                            SaveData.ExperiencePoints += 10;
                            break;
                        case Difficulty.Hard:
                            Console.WriteLine("Correct! You gained +15 EXP!");
                            SaveData.ExperiencePoints += 15;
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }

                summaryOrder.Enqueue(card); // Keep track of the order for summary
            }

            PrintSummary(summaryOrder, stopwatch, reviewed, correct, incorrect);
        }

        /// <summary>
        /// Converts a list of flashcards into a stack of flashcards.
        /// </summary>
        /// <param name="cards">The list of flashcards to populate the stack with.</param>
        /// <returns>A stack containing the flashcards from the input list, with the last item in the list at the top of the stack.</returns>
        public static Stack<IFlashcard> PopulateStack(List<IFlashcard> cards)
        {
            Stack<IFlashcard> stack = new Stack<IFlashcard>();

            foreach (var card in cards)
            {
                stack.Push(card);
            }

            return stack;
        }

        /// <summary>
        /// Executes a priority-based round-robin review mode for a collection of flashcards.
        /// Goes from Easy to Medium to Hard, repeating until all cards are reviewed.
        /// Priority queue is partitioned into three separate queues based on difficulty level.
        /// </summary>
        /// <param name="cards">A list of flashcards to be reviewed, categorized by difficulty levels.</param>
        public static void PriorityRoundRobinMode(List<IFlashcard> cards)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Priority round-robin mode selected.");
            Console.ForegroundColor = ConsoleColor.White;

            var flashcardPriority = PopulatePriorityQueue(cards);

            var easyCards = new Queue<IFlashcard>();
            var mediumCards = new Queue<IFlashcard>();
            var hardCards = new Queue<IFlashcard>();
            var summaryOrder = new Queue<IFlashcard>();

            foreach (var card in cards)
            {
                switch (card.Difficulty)
                {
                    case Difficulty.Easy:
                        easyCards.Enqueue(card);
                        break;
                    case Difficulty.Medium:
                        mediumCards.Enqueue(card);
                        break;
                    case Difficulty.Hard:
                        hardCards.Enqueue(card);
                        break;
                    default:
                        Console.WriteLine("Card difficulty not recognized. Did flashcard import correctly?");
                        break;
                }
            }

            int reviewed = 0;
            int correct = 0;
            int incorrect = 0;

            Difficulty nextDifficulty = Difficulty.Easy; // Start with Easy cards, keeps track of round-robin order

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            while (easyCards.Count + mediumCards.Count + hardCards.Count > 0) // While there are still cards in any of the queues
            {
                IFlashcard? card = null; // Initialize placeholder for the next card to review

                while (true) // Am I using too many while (true) loops?
                {
                    if (easyCards.Count > 0 && nextDifficulty == Difficulty.Easy)
                    {
                        card = easyCards.Dequeue();
                        break;
                    }
                    else if (mediumCards.Count > 0 && nextDifficulty == Difficulty.Medium)
                    {
                        card = mediumCards.Dequeue();
                        break;
                    }
                    else if (hardCards.Count > 0 && nextDifficulty == Difficulty.Hard)
                    {
                        card = hardCards.Dequeue();
                        break;
                    }

                    // If it reaches this point without finding a card, it means the current difficulty queue is empty
                    // Move to the next difficulty
                    switch (nextDifficulty)
                    {
                        case Difficulty.Easy:
                            nextDifficulty = Difficulty.Medium;
                            break;
                        case Difficulty.Medium:
                            nextDifficulty = Difficulty.Hard;
                            break;
                        case Difficulty.Hard:
                            nextDifficulty = Difficulty.Easy;
                            break;
                    }
                }

                if (card == null) // Should not happen, but just in case
                {
                    continue;
                }

                reviewed++;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nQuestion #{reviewed} ({card.Difficulty}): {card.Prompt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("The answer is: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string? userAnswer = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (string.IsNullOrWhiteSpace(userAnswer) || userAnswer.Trim().ToUpper() != card.Answer.ToUpper())
                {
                    incorrect++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Incorrect. The correct answer is: {card.Answer}");
                    Console.ForegroundColor = ConsoleColor.White;

                    if (SaveData.ReviewModeOn)
                    {
                        // Re-enqueue the card based on its difficulty
                        switch (card.Difficulty)
                        {
                            case Difficulty.Easy:
                                easyCards.Enqueue(card);
                                break;
                            case Difficulty.Medium:
                                mediumCards.Enqueue(card);
                                break;
                            case Difficulty.Hard:
                                hardCards.Enqueue(card);
                                break;
                            default:
                                Console.WriteLine("Card difficulty not recognized. Did flashcard import correctly?");
                                break;
                        }
                    }
                }
                else
                {
                    correct++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    switch (card.Difficulty)
                    {
                        case Difficulty.Easy:
                            Console.WriteLine("Correct! You gained +5 EXP!");
                            SaveData.ExperiencePoints += 5;
                            break;
                        case Difficulty.Medium:
                            Console.WriteLine("Correct! You gained +10 EXP!");
                            SaveData.ExperiencePoints += 10;
                            break;
                        case Difficulty.Hard:
                            Console.WriteLine("Correct! You gained +15 EXP!");
                            SaveData.ExperiencePoints += 15;
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }

                // Move to the next difficulty for the next iteration
                switch (nextDifficulty)
                {
                    case Difficulty.Easy:
                        nextDifficulty = Difficulty.Medium;
                        break;
                    case Difficulty.Medium:
                        nextDifficulty = Difficulty.Hard;
                        break;
                    case Difficulty.Hard:
                        nextDifficulty = Difficulty.Easy;
                        break;
                }

                summaryOrder.Enqueue(card); // Keep track of the order for summary
            }

            PrintSummary(summaryOrder, stopwatch, reviewed, correct, incorrect);
        }

        /// <summary>
        /// Populates a priority queue with flashcards, prioritizing them based on their difficulty level.
        /// Easy cards a priority of (1), followed by Medium (2), and Hard (3).
        /// Defaults to Easy priority (1) if the difficulty is unrecognized.
        /// </summary>
        /// <param name="cards">A list of flashcards to be added to the priority queue. Each flashcard's difficulty determines its priority.</param>
        /// <returns>A <see cref="PriorityQueue{TElement, TPriority}"/> containing the flashcards, where the priority is determined by the difficulty level.</returns>
        public static PriorityQueue<IFlashcard, int> PopulatePriorityQueue(List<IFlashcard> cards)
        {
            PriorityQueue<IFlashcard, int> priorityQueue = new PriorityQueue<IFlashcard, int>();

            foreach (var card in cards)
            {
                switch (card.Difficulty)
                {
                    case Difficulty.Easy:
                        priorityQueue.Enqueue(card, 1);
                        break;

                    case Difficulty.Medium:
                        priorityQueue.Enqueue(card, 2);
                        break;

                    case Difficulty.Hard:
                        priorityQueue.Enqueue(card, 3);
                        break;

                    default:
                        priorityQueue.Enqueue(card, 1);
                        Console.WriteLine("Priority defaulted to Easy. Did flashcard import correctly?");
                        break;
                }
            }

            return priorityQueue;
        }

        /// <summary>
        /// Presents flashcards to the user in a random order, allowing them to review and answer prompts.
        /// </summary>
        /// <param name="localCards">A list of flashcards to be reviewed. Each flashcard contains a prompt and an answer.</param>
        public static void ListRandomMode(List<IFlashcard> cards)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("List random mode selected.");
            Console.ForegroundColor = ConsoleColor.White;

            Random random = new Random();
            List<IFlashcard> localCards = [.. cards]; // Create a local copy to avoid modifying the original list
            List<IFlashcard> incorrectList = new List<IFlashcard>();
            var summaryOrder = new Queue<IFlashcard>();

            int reviewed = 0;
            int correct = 0;
            int incorrect = 0;

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            while (localCards.Count > 0)
            {
                int index = random.Next(localCards.Count);
                reviewed++;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nQuestion #{reviewed} ({localCards[index].Difficulty}): {localCards[index].Prompt}");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("The answer is: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string? userAnswer = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;

                if (string.IsNullOrWhiteSpace(userAnswer) || userAnswer.Trim().ToUpper() != localCards[index].Answer.ToUpper())
                {
                    incorrect++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Incorrect. The correct answer is: {localCards[index].Answer}");
                    Console.ForegroundColor = ConsoleColor.White;
                    summaryOrder.Enqueue(localCards[index]); // Keep track of the order for summary, do this before removing or index will be invalid
                    if (!SaveData.ReviewModeOn) { localCards.RemoveAt(index); } // Remove card if review mode is off
                }
                else
                {
                    correct++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    switch (localCards[index].Difficulty)
                    {
                        case Difficulty.Easy:
                            Console.WriteLine("Correct! You gained +5 EXP!");
                            SaveData.ExperiencePoints += 5;
                            break;
                        case Difficulty.Medium:
                            Console.WriteLine("Correct! You gained +10 EXP!");
                            SaveData.ExperiencePoints += 10;
                            break;
                        case Difficulty.Hard:
                            Console.WriteLine("Correct! You gained +15 EXP!");
                            SaveData.ExperiencePoints += 15;
                            break;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                    summaryOrder.Enqueue(localCards[index]); // Keep track of the order for summary, do this before removing or index will be invalid
                    if (SaveData.ReviewModeOn) { localCards.RemoveAt(index); } // Remove card if review mode is on
                }
            }

            PrintSummary(summaryOrder, stopwatch, reviewed, correct, incorrect);
        }

        public static void PrintSummary(Queue<IFlashcard> summaryOrder, Stopwatch stopwatch, int reviewed, int correct, int incorrect)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nThe results are in...");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"You looked at {reviewed} questions.");
            Console.WriteLine($"You got {correct} of them right!");
            Console.WriteLine($"You missed {incorrect} questions.");

            stopwatch.Stop();
            TimeSpan timeTaken = stopwatch.Elapsed;
            Console.WriteLine($"You finished in {timeTaken.Minutes} minutes and {timeTaken.Seconds} seconds!");

            double percent = (double)correct / reviewed * 100;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"\nYou scored a {percent:F1}%! ");

            switch (percent)
            {
                case >= 100:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("Your grade is an A+! Outstanding! Gained a bonus +100 EXP!");
                    SaveData.ExperiencePoints += 100;
                    break;
                case >= 90:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Your grade is a A! Excellent work! Gained a bonus +60 EXP!");
                    SaveData.ExperiencePoints += 60;
                    break;
                case >= 80:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Your grade is a B! Good job! Gained a bonus +30 EXP!");
                    SaveData.ExperiencePoints += 30;
                    break;
                case >= 70:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Your grade is a C! Not bad, but there's room for improvement. Gained a bonus +10 EXP!");
                    SaveData.ExperiencePoints += 10;
                    break;
                case >= 60:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Your grade is a D! Keep trying, you'll get there!");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.WriteLine("Your grade is a F! Keep practicing, you'll get better!");
                    break;
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("\nPress any key to continue...");
            Console.ReadKey();

            Console.WriteLine(); // For spacing

            SaveData.LevelUp(); // Check if user has leveled up
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine(); // For spacing

            StringBuilder stringBuilder = new StringBuilder(); // Using StringBuilder for efficiency with string concatenation

            stringBuilder.Append($"Mode: Queue. Reviewed: {reviewed}. Correct: {correct}. Incorrect: {incorrect}. Order: [");

            foreach (var card in summaryOrder)
            {
                stringBuilder.Append($"{card.Prompt} ({card.Difficulty}), ");
            }

            string summary = stringBuilder.ToString();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"{summary}\b\b]\n"); // \b\b to remove the last comma and space
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
