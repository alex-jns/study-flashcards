# Study Flashcards

A simple C# command line application that allows you to load flashcards from a .txt file and study.
Supports different study modes that repeat questions until answered correctly.

# Features

- Select from one of four study modes:
  - Queue mode: Missed questions repeat from first missed question
  - Stack mode: Missed questions repeat from last missed question
  - Priority round-robin mode: Missed questions repeat based on difficulty
  - List random mode: Missed questions repeat randomly
- Supports importing flashcards from a .txt file:
  - Each card has a question, answer, and difficulty.
- Correct questions award experience points and levels
- Supports saving and loading progress
- Settings to change study preferences
 
## Requirements

- Windows 10 or later (64-bit)

## Quick Start

### Option 1 - Download the release

1. Download the latest release from the [Releases](https://github.com/alex-jns/study-flashcards/releases) section of the repository.
2. Extract the downloaded archive to a desired location.
3. Navigate to the extracted folder and run the executable file (e.g., `StudyFlashcards.exe`).

### Option 2 - Clone and run

1. Clone the repository

```bash
git clone https://github.com/alex-jns/study-flashcards.git
cd study-flashcards
```

2. Restore and build

```bash
dotnet restore
dotnet build
```

3. Run

```bash
dotnet run --project "StudyFlashcards.csproj"
```

## Usage

1. When the program runs, you will be prompted to select a .txt file to import flashcards. It must follow this format:

```
Question?
Answer
Difficulty
;
```

An example.txt is included which shows:

```
2+2?
4
Easy
;
```

2. Change the settings or load from a save file if desired.
3. Select from one of four modes: Queue mode, Stack mode, Priority round-robin mode, and List random mode.
4. Attempt to answer the questions. Missed questions will repeat beased on select settings and selected study mode.
5. Experience will be rewarded upon flashcard deck completion along with a letter grade based on percentage of correct answers.
6. Save your profile if desired.

## Troubleshooting

- A .txt file must be selected on program start. In order to close the program you can: select any file, right-click close from the taskbar, or kill the process from the Task Manager.
