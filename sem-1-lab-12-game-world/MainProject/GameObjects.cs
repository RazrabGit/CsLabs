using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GameReplay;

namespace lab12;

public abstract class GameObject
{
    public readonly Position position;

    public GameObject(Position position)
    {
        this.position = position;
    }

    public abstract char MapSymbol { get; protected set; }

    public abstract string Interact(Player player);
}

public sealed class Monster : GameObject
{
    public Monster(Position position) : base(position) { }

    public override char MapSymbol { get; protected set; } = 'M';

    private const int monsterDamage = 10;

    public override string Interact(Player player)
    {
        if (player == null) throw new ArgumentNullException(nameof(player), "Player cannot be null");
        player.ApplyDamage(monsterDamage);
        return $"Монстр нанёс {monsterDamage} урона. Здоровье: {player.health}.";
    }
}

public sealed class Bonfire : GameObject
{
    public Bonfire(Position position) : base(position) { }

    public override char MapSymbol { get; protected set; } = 'F';

    private const int bonfireHeal = 5;

    public override string Interact(Player player)
    {
        if (player == null) throw new ArgumentNullException(nameof(player), "Player cannot be null");
        player.RegenHealth(bonfireHeal);
        return $"Костёр восстановил {bonfireHeal} здоровья. Здоровье: {player.health}.";
    }
}

public sealed class Chest : GameObject
{
    public Chest(Position position) : base(position) { }

    public override char MapSymbol { get; protected set; } = 'C';

    public bool bIsOpen { get; private set; }

    public override string Interact(Player player)
    {
        if (!bIsOpen)
        {
            bIsOpen = true;
            MapSymbol = 'c';
            return "Сундук открыт.";
        }
        return "Сундук уже открыт.";
    }
}

public sealed class Trap : GameObject
{
    public Trap(Position position) : base(position) { }

    public override char MapSymbol { get; protected set; } = 'T';

    private const int trapDamage = 15;

    public bool bIsActivated { get; private set; }

    public override string Interact(Player player)
    {
        if (!bIsActivated)
        {
            if (player == null) throw new ArgumentNullException(nameof(player), "Player cannot be null");
            bIsActivated = true;
            player.ApplyDamage(trapDamage);
            return $"Ловушка сработала и нанесла {trapDamage} урона. Здоровье: {player.health}.";
        }
        return "Ловушка уже сработала.";
         
    }
}


