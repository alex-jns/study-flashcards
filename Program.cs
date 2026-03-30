namespace StudyFlashcards
{
    /// <summary>
    /// A console-based Flashcard Study App in C# that reads flashcards from a text file
    /// </summary>
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ModeSelect.SelectMode(); // See ModeSelect.cs
        }
    }
}
