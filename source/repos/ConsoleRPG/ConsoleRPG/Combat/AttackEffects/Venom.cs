using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal class Venom : AttackEffect
{
    public Venom(int rounds, int rollChance, int damage)
        : base(rounds, rollChance, damage) { }

    public override void ApplyEffect(Player target) 
    {
        OngoingRounds[target] = Rounds;
        Console.WriteLine($"{target.Name} has been poisoned by venom.\n");
    }

    public override void RunEffect(Player target) 
    {
        ref bool active = ref CollectionsMarshal.GetValueRefOrAddDefault(Active, target, out bool existed);
        if (!existed) { RollEffect(target); }

        if (!active) { return; }

        int priorHealth = target.Health;
        target.TakeDamage(Damage);

        int finalDamage = priorHealth - target.Health;

        Console.WriteLine($"{target} is poisened by venom and lost {Damage} health.\n");

        OngoingRounds[target]--;

        if (OngoingRounds[target] == 0) { CleanEffect(target); }
    }

    public override void CleanEffect(Player target) {
        Active.Remove(target);
        OngoingRounds.Remove(target);

        Console.WriteLine($"{target} has been cured from venom.\n");
    }
}