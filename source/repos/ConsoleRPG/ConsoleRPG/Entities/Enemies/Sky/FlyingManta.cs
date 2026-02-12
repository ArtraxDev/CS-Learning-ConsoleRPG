internal class FlyingManta : Enemy 
{
    private const string name = "Flying Manta";

    private const int maxHealth = 70;
    private const int health = 70;

    private const int damage = 50;

    private static LootTable lootTable = new LootTable
    {
        Coins = 400
    };

    public FlyingManta() 
        : base(name, maxHealth, health, damage, lootTable) { }
}