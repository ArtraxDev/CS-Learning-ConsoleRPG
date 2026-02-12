using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

abstract class AttackEffect {
    public Dictionary<Player, bool> Active { get; protected set; }

    private int rollChance; 

    public int RollChance {
        get { return rollChance; }
        private set { rollChance = Math.Max(value, 0); }
    }

    private int rounds;

    public int Rounds {
        get { return rounds; }
        private set { rounds = Math.Max(value, 0); }
    }

    protected Dictionary<Player, int> OngoingRounds { get; set; }

    private int damage;

    public int Damage {
        get { return damage; }
        private set { damage = Math.Max(value, 0); }
    }

    public AttackEffect(int rounds, int rollChance, int damage)
    {
        OngoingRounds = new Dictionary<Player, int>();
        Active = new Dictionary<Player, bool>();

        Rounds = rounds;
        RollChance = (100 / rollChance) + 1; // Received as a percentage, transformed to denominator.
        Damage = damage;
    }

    private Random random = new Random();

    public void RollEffect(Player target) {
        ref bool active = ref CollectionsMarshal.GetValueRefOrAddDefault(Active, target, out bool existed);

        if (active) { return; }

        int roll = random.Next(1, rollChance);

        if (roll == 1) 
        {
            Active[target] = true;
            ApplyEffect(target);
        }
    }

    public abstract void ApplyEffect(Player target);
    public abstract void RunEffect(Player target);
    public abstract void CleanEffect(Player target);
}