class Sword : IItem
{
    public static string CategoryName { get; set; } = "Swords";
    
    public string ItemName { get; init; }

    public string Description { get; init; }

    private int damageBoost;

    public int DamageBoost
    { 
        get { return damageBoost; }
        set { damageBoost = Math.Max(value, 0); }
    }

    public LootTable Cost { get; init; }

    public Sword(string itemName, string description, int damageBoost, LootTable cost) 
    {
        ItemName = itemName;
        Description = description;
        DamageBoost = damageBoost;
        Cost = cost;
    }
}

class WoodenSword : Sword 
{
    public static string staticName = "Wooden Sword";

    public static string staticDesc = @"A cheap sword made from tree barks, forged in the forest.
        
Damage: 3";

    public static LootTable staticCost = new LootTable 
    {
        Coins = 50, 
        Wood = 10
    };

    public string Name => staticName;

    public string Description => staticDesc;

    public LootTable Cost => staticCost;

    public WoodenSword()
        : base(itemName: staticName, description: staticDesc, damageBoost: 3, cost: staticCost) { }
}

class StoneSword : Sword 
{
    public static string staticName = "Stone Sword";

    public static string staticDesc = @"A mediocre sword made of stone, forged in the ccave.
        
Damage: 5";

    public static LootTable staticCost = new LootTable 
    {
        Coins = 100,
        Stone = 10
    };

    public string Name => staticName;

    public string Description => staticDesc;

    public LootTable Cost => staticCost;

    public StoneSword()
        : base(itemName: staticName, description: staticDesc, damageBoost: 5, cost: staticCost) { }
}

class IronSword : Sword {
    public static string staticName = "Iron Sword";

    public static string staticDesc = @"A sharp sword made of iron, forged in the far depths of the cave.
        
Damage: 8";

    public static LootTable staticCost = new LootTable {
        Coins = 200,
        Iron = 10
    };

    public string Name => staticName;

    public string Description => staticDesc;

    public LootTable Cost => staticCost;

    public IronSword()
        : base(itemName: staticName, description: staticDesc, damageBoost: 80, cost: staticCost) { }
}