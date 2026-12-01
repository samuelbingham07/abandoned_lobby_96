using System.Collections.Generic;

public class PatchHistory
{
    public readonly List<Patch> Patches = new List<Patch>();

    public void Add(Patch patch)
    {
        Patches.Add(patch);
    }
}
