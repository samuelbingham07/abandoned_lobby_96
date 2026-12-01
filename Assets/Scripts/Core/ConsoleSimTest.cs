using UnityEngine;

public class ConsoleSimTest : MonoBehaviour
{
    public DataSet data;
    public SimConfig config = new SimConfig();
    public int batchesBeforePatch = 3;
    public int batchesAfterPatch = 4;
    public string patchTrait = "Shade";
    public int patchBreakpoint = 1;
    public float patchPercent = -70f;

    void Start()
    {
        string report = ConsoleSimReport.Run(data, config, batchesBeforePatch, batchesAfterPatch, patchTrait, patchBreakpoint, patchPercent);
        Debug.Log(report);
    }
}
