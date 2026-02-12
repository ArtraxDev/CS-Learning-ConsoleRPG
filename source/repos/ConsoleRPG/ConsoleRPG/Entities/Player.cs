using System.Security.AccessControl;
using System.Text;
using Microsoft.VisualBasic;
using Newtonsoft.Json;

internal class Player : IEntity, IDealsDamage
{
    public string Name { get; private set; }

    private int maxHealth;

    public int MaxHealth {
        get { return maxHealth; }
        private set { maxHealth = Math.Max(value, 0); }
    }

    private int health;

    public int Health 
    { 
        get { return health; } 
        set { health = Math.Min(Math.Max(value, 0), maxHealth); } 
    }

    private int damage;

    public int Damage 
    {
        get { return damage; }
        private set { damage = Math.Max(value, 0); }
    }

    public Data Data { get; set; }

    [JsonConstructor]
    public Player(string Name, int MaxHealth, int Health, int Damage, Data Data) {
        this.Data = Data;
        this.Data.Player = this;

        this.Name = Name;
        this.MaxHealth = MaxHealth;
        this.Health = Health;
        this.Damage = Damage;
    }

    public Player(string name, int maxHealth, int baseHealth, int baseDamage) 
    {
        Data = new Data(this);

        Name = name;
        MaxHealth = maxHealth;
        Health = baseHealth;
        Damage = baseDamage;
    }

    public int GetSwordBoost() {
        List<Sword> swords = Data.Items.Values
            .OfType<Sword>()
            .Where(s => s.GetType() != typeof(Sword))
            .ToList();

        int boost = 0;

        foreach (Sword sword in swords) 
        {
            boost = Math.Max(boost, sword.DamageBoost);
        }

        return boost;
    }

    public int GetDamageBoost() 
    {
        int swordBoost = GetSwordBoost();
        return swordBoost;
    }

    public void TakeDamage(int amount) 
    {
        Health -= amount;
    }

    public void DamageEnemy(Enemy target) {
        int priorHealth = target.Health;

        int damageBoost = GetDamageBoost();
        target.TakeDamage(Damage + damageBoost);

        int finalDamage = priorHealth - target.Health;

        Console.WriteLine(@$"{Name} attacked {target.Name} and dealt {finalDamage} damage!
Health: {priorHealth}/{target.MaxHealth} -> {target.Health}/{target.MaxHealth}
        ");
    }

    public void OnDeath(IDealsDamage killer) 
    {
        Console.WriteLine($"{Name} was killed by {killer.Name}!");
        GameStates.currentState = GameStates.GameState.MainMenu;
    }

    public void SyncData(Player source) 
    {
        Data = source.Data;

        Name = source.Name;
        MaxHealth = source.MaxHealth;
        Health = source.Health;
        Damage = source.Damage;
    }

    public void PickName() {
        Console.WriteLine("Write a name for your player.\n");
        Console.Write("Name: ");

        string? name = Console.ReadLine();

        while (name == null) {
            Console.WriteLine("\nThat is not a valid name, please enter a valid name.\n");
            Console.Write("Name: ");

            name = Console.ReadLine();
        }

        Console.WriteLine($"\nAre you sure you want your character to be called \"{name}\"?");
        Console.WriteLine("y/n (yes / no)\n");
        Console.Write("Response: ");

        string? input = Console.ReadLine();

        if (input == "y") 
        {
            Name = name;
            Console.WriteLine($"\nYour character has succesfully been named \"{name}\"!\n");
        }
    }

    public void GainLoot(LootTable loot) 
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("Rewards:\n");

        var properties = loot.GetType().GetProperties();

        foreach (var property in properties) 
        {
            int lootValue = (int)property.GetValue(loot)!;
            if (lootValue == 0) { continue; }


            var dataProperty = Data.GetType().GetProperty(property.Name)!;

            if (dataProperty != null) {
                int currentValue = (int)dataProperty.GetValue(Data)!;
                int newValue = currentValue + lootValue;

                dataProperty.SetValue(Data, newValue);

                sb.AppendLine($"{property.Name}: {currentValue} -> {newValue}");
            }
        }

        Console.WriteLine(sb.ToString());
    }
}