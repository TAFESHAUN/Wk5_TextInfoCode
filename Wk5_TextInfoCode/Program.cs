using System.Globalization;
using System.IO;

class PetCsvDemo
{
    static void Main(string[] args)
    {
        string csvPath = "pets.csv";

        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"Could not find {csvPath}. Please place pets.csv in the same folder as this executable.");
            Console.ReadKey();
            return;
        }

        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;

        string[] lines = File.ReadAllLines(csvPath);

        Console.WriteLine("=======================================================");
        Console.WriteLine("           PETS CSV - TextInfo Case Conversions         ");
        Console.WriteLine("=======================================================\n");

        // Skip the header row (index 0)
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] parts = line.Split(',');
            if (parts.Length < 3) continue;

            string petName = parts[0];
            string petType = parts[1];
            string age = parts[2];

            Console.WriteLine($"--- Pet #{i} | Raw CSV: \"{petName}, {petType}, {age}\" ---");

            // --------------------------------------------------
            // ToUpper(String)
            // --------------------------------------------------
            Console.WriteLine($"  ToUpper(String)  -> Name: {textInfo.ToUpper(petName),-12}  Type: {textInfo.ToUpper(petType)}");

            // --------------------------------------------------
            // ToLower(String)
            // --------------------------------------------------
            Console.WriteLine($"  ToLower(String)  -> Name: {textInfo.ToLower(petName),-12}  Type: {textInfo.ToLower(petType)}");

            // --------------------------------------------------
            // ToTitleCase(String)
            // --------------------------------------------------
            Console.WriteLine($"  ToTitleCase()    -> Name: {textInfo.ToTitleCase(petName.ToLower()),-12}  Type: {textInfo.ToTitleCase(petType.ToLower())}");

            // --------------------------------------------------
            // ToUpper(Char) - first character of petName
            // --------------------------------------------------
            char firstChar = petName[0];
            Console.WriteLine($"  ToUpper(Char)    -> First char of name '{firstChar}' => '{textInfo.ToUpper(firstChar)}'");

            // --------------------------------------------------
            // ToLower(Char) - first character of petType
            // --------------------------------------------------
            char typeFirstChar = petType[0];
            Console.WriteLine($"  ToLower(Char)    -> First char of type '{typeFirstChar}' => '{textInfo.ToLower(typeFirstChar)}'");

            // --------------------------------------------------
            // ToString() - describe the TextInfo object itself
            // --------------------------------------------------
            Console.WriteLine($"  ToString()       -> TextInfo: \"{textInfo}\"");

            Console.WriteLine();
        }

        Console.WriteLine("=======================================================");
        Console.WriteLine("Done! Press any key to exit.");
        Console.ReadKey();
    }
}