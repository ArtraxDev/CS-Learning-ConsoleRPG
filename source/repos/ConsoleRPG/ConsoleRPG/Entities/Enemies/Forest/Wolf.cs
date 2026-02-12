class Wolf : Enemy {
    private const string name = "Wolf";

    private const int maxHealth = 30;
    private const int health = 30;

    private const int damage = 10;

    private static LootTable lootTable = new LootTable {
        Coins = 20
    };

    public Wolf()
        : base(name, maxHealth, health, damage, lootTable) { }
}