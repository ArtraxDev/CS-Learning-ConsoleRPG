class Goblin : Enemy 
{
    private const string name = "Goblin";

    private const int maxHealth = 20;
    private const int health = 20;

    private const int damage = 5;

    private static LootTable lootTable = new LootTable
    {
        Coins = 10
    };

    public Goblin() 
        : base(name, maxHealth, health, damage, lootTable) { }
}