using System;

public static class FightResolver
{
    public static float WinChance(float powerA, float powerB, SimConfig config)
    {
        double a = Math.Pow(powerA, config.fightSharpness);
        double b = Math.Pow(powerB, config.fightSharpness);
        return (float)(a / (a + b));
    }
}
