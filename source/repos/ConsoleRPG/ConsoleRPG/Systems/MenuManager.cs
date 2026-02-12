internal static class MenuManager 
{
    public static GameStates.GameState GetGameState() 
    {
        Console.WriteLine(@"1) Map Exploration
2) Open Shop
3) Quit Game
        ");
        
        int input = Helper.ReadNumber(minRange: 1, maxRange: 4);

        Console.WriteLine();

        Dictionary<int, GameStates.GameState> states = new Dictionary<int, GameStates.GameState>
        {
            { 1, GameStates.GameState.Exploration },
            { 2, GameStates.GameState.Shop },
            { 4, GameStates.GameState.Quit }
        };

        return states[input];
    }

    public static int GetLocationIndex() {
        Console.WriteLine(@"1) Forest
2) Cave
3) Ocean (Req: Diving Mask)
4) Sky (Req: Jetpack)
5) Return
        "); 

        int input = Helper.ReadNumber(minRange: 1, maxRange: 5);
        Console.WriteLine();

        return input;
    }
}