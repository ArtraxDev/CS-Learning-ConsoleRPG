class EnviroGear : IItem
{
    public static string CategoryName { get; set; } = "Enviro-Gear";
    
    public string ItemName { get; init; }

    public string Description { get; init; }

    public LootTable Cost { get; init; }

    public EnviroGear(string itemName, string description, LootTable cost) 
    {
        ItemName = itemName;
        Description = description;
        Cost = cost;
    }
}

class DivingMask : EnviroGear {
    public static string staticName = "Diving Mask";

    public static string staticDesc = "An advanced piece of gear that allows you to breath underwater.";

    public static LootTable staticCost = new LootTable {
        Coins = 1000,
        Iron = 10
    };

    public string Name => staticName;

    public string Description => staticDesc;

    public LootTable Cost => staticCost;

    public DivingMask()
        : base(itemName: staticName, cost: staticCost, description: staticDesc) { }
}


class Jetpack : EnviroGear
{
    public static string staticName = "Jetpack";

    public static string staticDesc = "A highly advanced piece of gear that allows you to travel to the sky.";

    public static LootTable staticCost = new LootTable 
    {
        Coins = 2000, 
        Iron = 20
    };

    public string Name => staticName;

    public string Description => staticDesc;

    public LootTable Cost => staticCost;

    public Jetpack()
        : base(itemName: staticName, cost: staticCost, description: staticDesc) { }
}
