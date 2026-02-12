class SkyJelly : Enemy {
    private const string name = "Sky Jelly";

    private const int maxHealth = 60;
    private const int health = 60;

    private const int damage = 40;

    private static LootTable lootTable = new LootTable {
        Coins = 15
    };

    public SkyJelly()
        : base(name, maxHealth, health, damage, lootTable) { }

    private AttackEffect effect = new Venom(rounds: 2, rollChance: 30, damage: 20);

    public override void DamagePlayer(Player target) {
        int priorHealth = target.Health;
        target.TakeDamage(Damage);

        int finalDamage = priorHealth - target.Health;

        Console.WriteLine($"{Name} attacked {target.Name} and dealt {finalDamage} damage!\n");

        effect.RunEffect(target);

        Console.WriteLine($"Health: {priorHealth}/{target.MaxHealth} -> {target.Health}/{target.MaxHealth}\n");
    }
}