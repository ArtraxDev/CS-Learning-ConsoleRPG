internal class Troll : Enemy 
{
    private const string name = "Troll";

    private const int maxHealth = 60;
    private const int health = 60;

    private const int damage = 20;

    private static LootTable lootTable = new LootTable
    {
        Coins = 50,
        Stone = 1
    };

    public Troll() 
        : base(name, maxHealth, health, damage, lootTable) { }
}