internal class Shark : Enemy 
{
    private const string name = "Shark";

    private const int maxHealth = 60;
    private const int health = 60;

    private const int damage = 40;

    private static LootTable lootTable = new LootTable
    {
        Coins = 100
    };

    public Shark() 
        : base(name, maxHealth, health, damage, lootTable) { }
}