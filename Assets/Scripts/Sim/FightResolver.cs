public static class FightResolver
{
    public static float WinChance(float powerA, float powerB)
    {
        float a = powerA * powerA;
        float b = powerB * powerB;
        return a / (a + b);
    }
}
