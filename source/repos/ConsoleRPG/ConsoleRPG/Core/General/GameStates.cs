using System.Runtime.InteropServices;
using System.Threading.Tasks;

internal static class GameStates 
{
    public enum GameState
    {
        MainMenu,
        Exploration,
        Shop,
        Quit
    }

    public static GameState currentState = GameState.MainMenu;

    private static bool running = true;

    public static Player player;

    static GameStates()  { player = new Player(name: "Player", maxHealth: 100, baseHealth: 100, baseDamage: 20); }

    static async Task Main(string[] args) 
    {
        await player.Data.LoadData();

        Dictionary<GameState, Func<Task>> stateHandlers = new Dictionary<GameState, Func<Task>>
        {
            { GameState.MainMenu, HandleMainMenu },
            { GameState.Exploration, HandleExploration },
            { GameState.Shop, HandleShop },
            { GameState.Quit, HandleExit }
        };

        while (running) 
        {
            await stateHandlers[currentState]();
        }
    }

    private static Task HandleMainMenu() 
    {
        GameState newState = MenuManager.GetGameState();
        currentState = newState;

        return Task.CompletedTask;
    }

    private static Dictionary<int, ILocation> locations = new Dictionary<int, ILocation> 
    {
        { 1, new Forest(minEnemies: 3, maxEnemies: 5) },
        { 2, new Cave(minEnemies: 4, maxEnemies: 5) },
        { 3, new Ocean(minEnemies: 3, maxEnemies: 4) },
        { 4, new Sky(minEnemies: 3, maxEnemies: 4) }
    };

    private static async Task HandleExploration() 
    {
        int locationIndex = MenuManager.GetLocationIndex();
        if (locationIndex == 5) { currentState = GameState.MainMenu; return; }

        ILocation location = locations[locationIndex];

        bool meetsReq = location.MeetsRequirements();

        while (!meetsReq) {
            Console.WriteLine("You don't meet the requirements to enter this location.\n");

            locationIndex = MenuManager.GetLocationIndex();
            if (locationIndex == 5) { currentState = GameState.MainMenu; return; }

            location = locations[locationIndex];
            meetsReq = location.MeetsRequirements();
        }

        await location.Travel();
        player.Health = player.MaxHealth;

        currentState = GameState.MainMenu;
    }

    private static Task HandleShop() 
    {
        ShopManager.OpenShop();

        currentState = GameState.MainMenu;

        return Task.CompletedTask;
    }

    private static async Task HandleExit() 
    {
        running = false;
        await player.Data.SaveData();

        Console.WriteLine("Quit the game.");
    }
}   