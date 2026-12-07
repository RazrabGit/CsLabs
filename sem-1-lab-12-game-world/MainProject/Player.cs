using GameReplay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace lab12;

public sealed class Player
{
    public readonly int maxHealth;
    public int health { get; private set; }

    public Player(int maxHealth)
    {
        this.maxHealth = maxHealth;
        health = maxHealth;
    }

    public void ApplyDamage(int damage)
    {
        if (damage < 0) throw new ArgumentOutOfRangeException(nameof(damage), "Damage cannot be zero or less than zero");
        health = Math.Clamp(health - damage, 0, maxHealth);
    }

    public void RegenHealth(int regenValue)
    {
        if (regenValue < 0) throw new ArgumentOutOfRangeException(nameof(regenValue), "Health to regenerate cannot be zero or less than zero");
        health = Math.Clamp(health + regenValue, 0, maxHealth);
    }
}
