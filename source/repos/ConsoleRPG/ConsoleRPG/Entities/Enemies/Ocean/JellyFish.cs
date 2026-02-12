class JellyFish : Enemy {
    private const string name = "JellyFish";

    private const int maxHealth = 50;
    private const int health = 50;

    private const int damage = 30;

    private static LootTable lootTable = new LootTable {
        Coins = 150
    };

    public JellyFish()
        : base(name, maxHealth, health, damage, lootTable) { }

    private AttackEffect effect = new Venom(rounds: 2, rollChance: 15, damage: 15);

    public override void DamagePlayer(Player target) 
    {
        int priorHealth = target.Health;
        target.TakeDamage(Damage);

        int finalDamage = priorHealth - target.Health;

        Console.WriteLine($"{Name} attacked {target.Name} and dealt {finalDamage} damage!\n");

        effect.RunEffect(target);

        Console.WriteLine($"Health: {priorHealth}/{target.MaxHealth} -> {target.Health}/{target.MaxHealth}\n");
    }
}