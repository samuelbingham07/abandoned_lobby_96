using System.Collections.Generic;

public class PatchHistory
{
    public List<Patch> patches = new();

    public void Add(Patch patch)
    {
        patches.Add(patch);
    }
}
