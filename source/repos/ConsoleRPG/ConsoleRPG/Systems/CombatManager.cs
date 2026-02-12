using System.Reflection;
using System.Threading.Tasks;

internal static class CombatManager 
{
    private static void RequestMove(Player player) 
    {
        Console.WriteLine("Press enter to make a move!\n");

        while (Console.ReadKey(false).Key != ConsoleKey.Enter) { }
    }

    public static async Task StartCombat(Player player, Enemy enemy) 
    {
        Console.WriteLine($"A battle has started between {player.Name} and {enemy.Name}!\n");

        while (true) {
            RequestMove(player);

            player.DamageEnemy(enemy);

            await Task.Delay(1000);

            if (enemy.Health == 0) { enemy.OnDeath(player); await Task.Delay(1000); EndCombat(player); return; }

            enemy.DamagePlayer(player);

            await Task.Delay(1000);

            if (player.Health == 0) { player.OnDeath(enemy); await Task.Delay(1000); EndCombat(enemy); return; }
        }
    }

    private static void EndCombat(IEntity winner) 
    {
        Console.WriteLine($"{winner.Name} has won the battle.\n");
    }
}