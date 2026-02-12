using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

internal static class ShopManager 
{
    private static Type[] allTypes = Assembly.GetExecutingAssembly().GetTypes();

    private static Type[] baseItemClasses = allTypes
        .Where(t =>
            typeof(IItem).IsAssignableFrom(t) &&
            !t.IsInterface &&
            t.BaseType == typeof(object)
        )
        .ToArray();

    private static Dictionary<string, Type> itemClasses;

    static ShopManager() {
        itemClasses = new Dictionary<string, Type>();

        foreach (var baseType in baseItemClasses) {
            var categorySubClasses = allTypes
                .Where(t => t.IsSubclassOf(baseType) && !t.IsAbstract);

            var categoryNameField = baseType.GetProperty("CategoryName");
            if (categoryNameField == null) { continue; }

            foreach (var subType in categorySubClasses) {
                var costField = subType.GetField("staticCost");
                if (costField == null) { continue; }

                var nameField = subType.GetField("staticName")!;
                string itemName = (string)nameField.GetValue(null)!;

                itemClasses[itemName] = subType;
            }
        }
    }

    public static bool HasMaterials(LootTable costTable) 
    {
        Player player = GameStates.player;

        var itemProperties = costTable.GetType().GetProperties();
        Type dataType = player.Data.GetType();

        foreach (var itemProperty in itemProperties) 
        {
            int itemPropCost = (int)itemProperty.GetValue(costTable)!;
            
            var playerProperty = dataType.GetProperty(itemProperty.Name)!;
            int playerPropValue = (int)playerProperty.GetValue(player.Data)!;

            if (itemPropCost > playerPropValue) { return false; }
        }

        return true;
    }

    public static bool SpendMaterials(LootTable costTable) {
        Player player = GameStates.player;

        var itemProperties = costTable.GetType().GetProperties();
        Type dataType = player.Data.GetType();

        foreach (var itemProperty in itemProperties) {
            int itemPropCost = (int)itemProperty.GetValue(costTable)!;

            var playerProperty = dataType.GetProperty(itemProperty.Name)!;
            int playerPropValue = (int)playerProperty.GetValue(player.Data)!;

            playerProperty.SetValue(player.Data, playerPropValue - itemPropCost);
        }

        return true;
    }

    public static void BuyItem(Type itemType) 
    {
        Player player = GameStates.player;

        var nameField = itemType.GetField("staticName")!;
        string itemName = (string)nameField.GetValue(itemType)!;

        if (player.Data.Items.ContainsKey(itemName)) 
        {
            Console.WriteLine("You already own this item.\n");
            return;
        }

        var costField = itemType.GetField("staticCost")!;
        LootTable costTable = (LootTable)costField.GetValue(itemType)!;

        if (HasMaterials(costTable)) 
        {
            SpendMaterials(costTable);

            Console.WriteLine($"You succesfully bought \"{itemName}\"!\n");

            IItem item = (IItem)Activator.CreateInstance(itemType)!;
            player.Data.Items[itemName] = item;
        } else {
            Console.WriteLine($"You don't have enough resources to purchase \"{itemName}\".\n");
        }
    }

    public static void DisplayShopItems() 
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Shop:");

        foreach (var baseType in baseItemClasses) {
            var categorySubClasses = allTypes
                .Where(t => t.IsSubclassOf(baseType) && !t.IsAbstract);

            var categoryNameField = baseType.GetProperty("CategoryName");
            if (categoryNameField == null) { continue; }

            sb.AppendLine($"\n{categoryNameField.GetValue(null)}:\n");

            foreach (var subType in categorySubClasses) {
                var costField = subType.GetField("staticCost");
                if (costField == null) { continue; }

                var nameField = subType.GetField("staticName")!;
                string itemName = (string)nameField.GetValue(null)!;

                LootTable costTable = (LootTable)costField.GetValue(null)!;
               
                sb.AppendLine($"{itemName}: {costTable.FormatShortPrice()}");
            }
        }

        Console.WriteLine(sb.ToString());
    }

    public static Type? SelectShopItem() 
    {
        Console.WriteLine("Enter an item name to select it, or press escape to return.\n");
        Console.Write("Item Name: ");

        string? input = Helper.ReadLineOrEsc();
        if (input == null) { return null; }

        input = Helper.CapitalizeWords(input);

        ref Type itemClass = ref CollectionsMarshal.GetValueRefOrNullRef(itemClasses, input);

        while (Unsafe.IsNullRef(ref itemClass)) {
            Console.WriteLine($"There is no item called \"{input}\", please enter a valid item name.\n");
            Console.Write("Item Name: ");

            input = Helper.ReadLineOrEsc();
            if (input == null) { return null; }

            input = Helper.CapitalizeWords(input);

            itemClass = ref CollectionsMarshal.GetValueRefOrNullRef(itemClasses, input);
        }

        return itemClass;
    }

    public static void DisplayItemMenu(Type itemType) 
    {
        var nameField = itemType.GetField("staticName")!;
        string itemName = (string)nameField.GetValue(null)!;

        var descField = itemType.GetField("staticDesc")!;
        string description = (string)descField.GetValue(null)!;

        var costField = itemType.GetField("staticCost")!;
        LootTable costTable = (LootTable)costField.GetValue(null)!;

        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"{itemName}:\n");
        sb.AppendLine($"{description}\n");
        sb.AppendLine(costTable.FormatFullPrice());
        sb.AppendLine($"Press enter to buy.\nPress backspace to return.");

        Console.WriteLine(sb.ToString());

        while (true) {
            ConsoleKey inputKey = Console.ReadKey().Key;
            
            if (inputKey == ConsoleKey.Backspace) 
            {
                OpenShop();
                return;
            }

            if (inputKey == ConsoleKey.Enter) {
                BuyItem(itemType);
                return;
            }
        }
    }

    public static void OpenShop() {
        DisplayShopItems();

        Type? selectedItem = SelectShopItem();
        if (selectedItem == null) { return; }

        DisplayItemMenu(selectedItem);
    }
}