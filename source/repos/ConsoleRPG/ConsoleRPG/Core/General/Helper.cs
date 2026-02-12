using System.Globalization;
using System.Text;

internal static class Helper 
{
    public static int ReadNumber(int minRange, int maxRange) 
    {
        while (true) {
            Console.Write("Input: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int result)) {
                bool isInMinRange = minRange == -1 ? true : result >= minRange;
                bool isInMaxRange = maxRange == -1 ? true : result <= maxRange;

                if (isInMinRange && isInMaxRange) 
                    { return result; } else { Invalid(); }
            } else { Invalid(); }

            void Invalid() 
            {
                Console.WriteLine(@$"
Your input: ""{input}"", is not a valid number. 
Please enter a valid number in the range of {minRange} to {maxRange}.
                ");
            }
        }
    }

    public static string? ReadLineOrEsc() 
    {
        StringBuilder sb = new StringBuilder();

        while (true) 
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            ConsoleKey key = keyInfo.Key;

            if (key == ConsoleKey.Escape) 
            {
                Console.WriteLine("\n");
                return null;
            }

            if (key == ConsoleKey.Enter) 
            {
                if (sb.Length > 0) {
                    Console.WriteLine("\n");
                    return sb.ToString(); 
                }
            }

            if (key == ConsoleKey.Backspace) 
            {
                if (sb.Length > 0) { 
                    sb.Length--;
                    Console.Write("\b \b");
                }
            }

            if (key == ConsoleKey.Spacebar) 
            {
                sb.Append(' ');
                Console.Write(' ');
            }

            if (char.IsLetter(keyInfo.KeyChar)) {
                sb.Append(keyInfo.KeyChar);
                Console.Write(keyInfo.KeyChar);
            }
        }
    }
    public static string CapitalizeWords(string input) {
        if (string.IsNullOrWhiteSpace(input)) return input;

        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        return textInfo.ToTitleCase(input.ToLower());
    }
}