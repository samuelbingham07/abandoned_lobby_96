using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public DataSet data;
    public SimConfig config = new();

    public bool printConsoleTest = true;
    public int batchesBeforePatch = 3;
    public int batchesAfterPatch = 4;
    public string patchTrait = "Shade";
    public int patchBreakpoint = 1;
    public float patchPercent = -70f;

    public BatchRunner runner;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        if (printConsoleTest)
        {
            Debug.Log(ConsoleSimReport.Run(data, config, batchesBeforePatch, batchesAfterPatch, patchTrait, patchBreakpoint, patchPercent));
        }
        runner = new BatchRunner(data, config);
    }
}
