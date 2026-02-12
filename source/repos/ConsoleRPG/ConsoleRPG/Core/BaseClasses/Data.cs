using Newtonsoft.Json;

internal class Data 
{
    private int coins = 0;

    public int Coins 
    { 
        get { return coins; } 
        set { coins = Math.Max(value, 0); }
    }

    private int wood = 0;

    public int Wood {
        get { return wood; }
        set { wood = Math.Max(value, 0); }
    }

    private int stone = 0;

    public int Stone {
        get { return stone; }
        set { stone = Math.Max(value, 0); }
    }

    private int iron = 0;

    public int Iron {
        get { return iron; }
        set { iron = Math.Max(value, 0); }
    }

    public Dictionary<string, IItem> Items { get; set; }

    [JsonIgnore]
    public Player Player { get; set; } = null!;

    [JsonConstructor]
    public Data(int Coins, int Wood, int Stone, int Iron) 
    {
        this.Coins = Coins;
        this.Wood = Wood;
        this.Stone = Stone;
        this.Iron = Iron;

        Items = new Dictionary<string, IItem>();
    }

    public Data(Player player) 
    {
        Player = player;
        Items = new Dictionary<string, IItem>();
    }

    public bool dataSafe = false;

    public async Task SaveData() 
    {
        if (!dataSafe) 
        { 
            Console.WriteLine($"Data wasn't marked as safe, saving process discontinued.\n"); 
            return; 
        }

        var settings = new JsonSerializerSettings {
            TypeNameHandling = TypeNameHandling.Auto
        };

        string fileName = "ConsoleRPGData.json";
        string jsonString = JsonConvert.SerializeObject(Player, Formatting.Indented, settings);

        Console.WriteLine($"Saving data...\n");

        await File.WriteAllTextAsync(fileName, jsonString);

        Console.WriteLine($"Succesfully saved data.\n");
    }

    public async Task LoadData() {
        string fileName = "ConsoleRPGData.json";

        if (File.Exists(fileName)) {
            var settings = new JsonSerializerSettings {
                TypeNameHandling = TypeNameHandling.Auto
            };
    
            string jsonString = await File.ReadAllTextAsync(fileName);
            Player? loadedPlayer = JsonConvert.DeserializeObject<Player>(jsonString, settings);

            if (loadedPlayer != null) 
            {
                Console.WriteLine($"Data found.\n");
                Console.WriteLine($"Loading data...\n");

                Player.SyncData(loadedPlayer);

                Console.WriteLine($"Succesfully loaded data.\n");

                Player.Data.dataSafe = true;

                Console.WriteLine("Data marked as safe.\n");
            } else {
                Console.WriteLine("An issue occured when loading data.\n");
            }
        } else {
            Console.WriteLine("No data found to load.\n");
            dataSafe = true;

            Player.PickName();
        }
    }
}