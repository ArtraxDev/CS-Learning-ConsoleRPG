using System.ComponentModel;

internal class Enemy : IEntity, IDealsDamage
{
    public string Name { get; private set; }

    private int maxHealth;

    public int MaxHealth {
        get { return maxHealth; }
        set { maxHealth = Math.Max(value, 1); }
    }

    private int health;

    public int Health    
    {
        get { return health; }
        set { health = Math.Min(Math.Max(value, 0), maxHealth); }
    }

    private int damage;

    public int Damage {
        get { return damage; }
        set { damage = Math.Max(value, 0); }
    }

    LootTable? lootTable;

    public Enemy(string name, int maxHealth, int health, int damage, LootTable? lootTable) {
        Name = name;
        MaxHealth = maxHealth;
        Health = health;
        Damage = damage;

        if (lootTable != null) { this.lootTable = lootTable; }
    }

    public virtual void TakeDamage(int amount) 
    {
        Health -= amount;
    }

    public virtual void DamagePlayer(Player target) 
    {
        int priorHealth = target.Health;
        target.TakeDamage(Damage);

        int finalDamage = priorHealth - target.Health;

        Console.WriteLine(@$"{Name} attacked {target.Name} and dealt {finalDamage} damage!
Health: {priorHealth}/{target.MaxHealth} -> {target.Health}/{target.MaxHealth}
        ");
    }

    public virtual void OnDeath(Player killer) {
        Console.WriteLine($"{Name} was killed by {killer.Name}!\n");
        if (lootTable != null) { killer.GainLoot(lootTable); }
    }
}

