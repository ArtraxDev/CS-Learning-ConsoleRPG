internal class Vulture : Enemy {
    private const string name = "Vulture";

    private const int maxHealth = 60;
    private const int health = 60;

    private const int damage = 60;

    private static LootTable lootTable = new LootTable {
        Coins = 400
    };

    public Vulture()
        : base(name, maxHealth, health, damage, lootTable) { }
}