internal class Bat : Enemy 
{
    private const string name = "Goblin";

    private const int maxHealth = 40;
    private const int health = 40;

    private const int damage = 12;

    private static LootTable lootTable = new LootTable
    {
        Coins = 30
    };

    public  Bat() 
        : base(name, maxHealth, health, damage, lootTable) { }
}