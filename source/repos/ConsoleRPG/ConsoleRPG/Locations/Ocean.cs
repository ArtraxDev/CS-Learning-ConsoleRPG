using System.Runtime.InteropServices;

internal class Ocean : ILocation {
    private int minEnemies;

    private int MinEnemies {
        get { return minEnemies; }
        set { minEnemies = Math.Max(value, 1); }
    }

    private int maxEnemies;

    private int MaxEnemies {
        get { return maxEnemies; }
        set { maxEnemies = Math.Max(value, 1); }
    }

    private Enemy[] enemies = {
        new Shark(),
        new JellyFish(),
        new SeaSnake()
    };

    private LootTable lootTable = new LootTable {
        Coins = 500
    };

    private int enemiesLeft;
    private bool inLocation = false;

    public Ocean(int minEnemies, int maxEnemies) {
        MinEnemies = minEnemies;
        MaxEnemies = maxEnemies;
    }

    private Random random = new Random();

    public async Task Continue() {
        Player traveler = GameStates.player;

        Enemy template = enemies[random.Next(enemies.Length)];
        Enemy enemy = (Enemy)Activator.CreateInstance(template.GetType())!;

        Console.WriteLine($"A {enemy.Name} sneaked up on you, prepare for battle!\n");

        await CombatManager.StartCombat(traveler, enemy);

        if (traveler.Health == 0) { Flee(); return; }

        enemiesLeft--;

        if (enemiesLeft == 0) {
            Complete();
        }
    }

    public async Task Travel() {
        enemiesLeft = random.Next(MinEnemies, MaxEnemies + 1);
        Console.WriteLine($"You have made it into the ocean. Keep your guard up!\n");

        inLocation = true;

        while (inLocation && enemiesLeft > 0) {
            Console.WriteLine($"Press enter to continue.\n");

            while (Console.ReadKey().Key != ConsoleKey.Enter) { }

            await Continue();
        }
    }

    public void Flee() {
        Player traveler = GameStates.player;
        inLocation = false;

        Console.WriteLine($"You fleed the ocean.\n");
    }

    public void Complete() {
        Player traveler = GameStates.player;
        inLocation = false;

        Console.WriteLine($"You have made your way through the ocean!\n");
        traveler.GainLoot(lootTable);
    }

    public bool MeetsRequirements() 
    { 
        if (GameStates.player.Data.Items.ContainsKey("Diving Mask")) { return true; } 
        return false; 
    }
}