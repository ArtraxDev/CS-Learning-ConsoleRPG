class Spider : Enemy {
    private const string name = "Spider";

    private const int maxHealth = 25;
    private const int health = 25;

    private const int damage = 8;

    private static LootTable lootTable = new LootTable {
        Coins = 15
    };

    public Spider()
        : base(name, maxHealth, health, damage, lootTable) { }

    private AttackEffect effect = new Venom(rounds: 2, rollChance: 20, damage: 5);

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