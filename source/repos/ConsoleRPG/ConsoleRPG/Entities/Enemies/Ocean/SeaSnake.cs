class SeaSnake : Enemy {
    private const string name = "Sea Snake";

    private const int maxHealth = 55;
    private const int health = 55;

    private const int damage = 35;

    private static LootTable lootTable = new LootTable {
        Coins = 150
    };

    public SeaSnake()
        : base(name, maxHealth, health, damage, lootTable) { }

    private AttackEffect effect = new Venom(rounds: 3, rollChance: 20, damage: 10);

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