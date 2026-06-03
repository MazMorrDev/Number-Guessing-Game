using System.Diagnostics;

namespace NumberGuessingGame;

public class RecordService(StorageService storageService)
{
    private readonly StorageService _storageService = storageService;

    public void CreateRecord(int attempts, Stopwatch stopwatch, Difficulty difficulty)
    {
        Record record = new()
        {
            Attempts = attempts,
            Difficulty = difficulty,
            Time = stopwatch.Elapsed.Seconds.ToString()
        };
        List<Record> records = _storageService.Load();
        Record? storedRecord = records.FirstOrDefault(record => record.Difficulty == difficulty);
        if (storedRecord == null)
        {
            records.Add(record);
            _storageService.Save(records);
        }
        else if (storedRecord.Attempts <= record.Attempts)
        {
            ConsoleWriter.WriteWithBackColor("Congratulations you have a new record", ConsoleColor.Green);
            records.Remove(storedRecord);
            records.Add(record);
            _storageService.Save(records);
        }
    }

    public void ShowRecords()
    {
        var records = _storageService.Load();

        ConsoleWriter.WriteWithFontColor("Difficulty | Attempts | Time", ConsoleColor.DarkGreen);
        foreach (var item in records)
        {
            Console.WriteLine($"{item.Difficulty} | {item.Attempts} | {item.Time}");
        }
    }
}
