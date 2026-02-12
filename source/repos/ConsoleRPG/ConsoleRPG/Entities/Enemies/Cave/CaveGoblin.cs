internal class CaveGoblin : Enemy 
{
    private const string name = "Cave Goblin";

    private const int maxHealth = 50;
    private const int health = 50;

    private const int damage = 15;

    private static LootTable lootTable = new LootTable
    {
        Coins = 40
    };

    public CaveGoblin() 
        : base(name, maxHealth, health, damage, lootTable) { }
}