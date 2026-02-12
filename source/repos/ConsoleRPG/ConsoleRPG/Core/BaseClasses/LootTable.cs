using System.Data.SqlTypes;
using System.Text;

internal class LootTable {
    public int Coins { get; set; }
    public int Wood { get; set; }
    public int Stone { get; set; }
    public int Iron { get; set; }

    public string FormatShortPrice() 
    {
        StringBuilder sb = new StringBuilder();

        var properties = this.GetType().GetProperties();
        int iterations = 0;

        foreach (var property in properties) {
            iterations++;

            int value = (int)property.GetValue(this)!;
            if (value == 0) { continue; }

            sb.Append($"{property.Name}: {value}");
            sb.Append(", ");
        }

        sb.Remove(sb.Length - 2, 2);

        return sb.ToString();
    }

    public string FormatFullPrice() {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Price:\n");

        var properties = this.GetType().GetProperties();
        int iterations = 0;

        foreach (var property in properties) {
            iterations++;

            int value = (int)property.GetValue(this)!;
            if (value == 0) { continue; }

            sb.AppendLine($"{property.Name}: {value}");
        }

        return sb.ToString();
    }
}