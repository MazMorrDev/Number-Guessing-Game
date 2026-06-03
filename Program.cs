using System.Diagnostics;
using NumberGuessingGame;

StorageService storageService = new();
RecordService recordService = new(storageService);
PhaseChooser phaseChooser = new(recordService);

Console.WriteLine("Welcome to the Number Guessing Game!\n" +
"I'm thinking of a number between 1 and 100.\n" +
"You have a number of chances to guess the correct number in depends of the difficulty that you choose.\n\n");

while (true)
{
    Random random = new();
    int randomNumber = random.Next(1, 101); // This generates a random number between 1 and 100

    int? triesNumber = phaseChooser.ChooseDifficulty();
    if (triesNumber == null) return;

    phaseChooser.StartGame(triesNumber, randomNumber);

    Console.WriteLine("\nDo you want to play again?" +
    "\nType \"n\" if not or press Enter key to play again." +
    "\nType \"r\" for watch actual records");

    string? input = Console.ReadLine();
    if (input == "n") return;
    if (input == "r") {
        recordService.ShowRecords();
        Console.WriteLine("\nPress enter when you want to continue\n");
        Console.ReadLine();
    }
}

