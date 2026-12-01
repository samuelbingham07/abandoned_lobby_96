using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class StarterDataBuilder
{
    const string DataFolder = "Assets/Data";
    const string DataSetPath = "Assets/Data/DataSet.asset";
    const string ScenePath = "Assets/Scenes/Main.unity";

    static readonly (string name, string hex, int[] breakpoints, float[] bonuses)[] TraitTable =
    {
        ("Bulwark",  "#8A96A3", new[] { 2, 4 }, new[] { 0.12f, 0.30f }),
        ("Ember",    "#C2703D", new[] { 2, 4 }, new[] { 0.15f, 0.35f }),
        ("Tidal",    "#4F86A6", new[] { 2, 4 }, new[] { 0.12f, 0.32f }),
        ("Duelist",  "#B5A04A", new[] { 2, 4 }, new[] { 0.15f, 0.33f }),
        ("Arcane",   "#8C6BB1", new[] { 2, 4 }, new[] { 0.14f, 0.34f }),
        ("Feral",    "#6F9A52", new[] { 3, 5 }, new[] { 0.20f, 0.45f }),
        ("Sentinel", "#A8A27E", new[] { 2, 3 }, new[] { 0.10f, 0.22f }),
        ("Shade",    "#6B5A8E", new[] { 2, 4 }, new[] { 0.15f, 0.35f }),
    };

    static readonly (string name, int cost, string[] traits)[] UnitTable =
    {
        ("Pike", 1, new[] { "Bulwark", "Duelist" }),
        ("Cinder", 1, new[] { "Ember", "Feral" }),
        ("Rill", 1, new[] { "Tidal", "Arcane" }),
        ("Thorn", 1, new[] { "Feral", "Sentinel" }),
        ("Wisp", 1, new[] { "Shade", "Arcane" }),
        ("Brick", 1, new[] { "Bulwark", "Sentinel" }),
        ("Spark", 1, new[] { "Ember", "Duelist" }),
        ("Marrow", 2, new[] { "Shade", "Feral" }),
        ("Gale", 2, new[] { "Tidal", "Duelist" }),
        ("Kiln", 2, new[] { "Ember", "Bulwark" }),
        ("Lantern", 2, new[] { "Arcane", "Sentinel" }),
        ("Fang", 2, new[] { "Feral", "Duelist" }),
        ("Mire", 2, new[] { "Tidal", "Shade" }),
        ("Ward", 2, new[] { "Bulwark", "Arcane" }),
        ("Pyre", 3, new[] { "Ember", "Arcane" }),
        ("Undertow", 3, new[] { "Tidal", "Bulwark" }),
        ("Vesper", 3, new[] { "Shade", "Duelist" }),
        ("Alpha", 3, new[] { "Feral", "Bulwark" }),
        ("Oracle", 3, new[] { "Arcane", "Shade" }),
        ("Bastion", 3, new[] { "Sentinel", "Tidal" }),
    };

    static readonly (string name, string[] units)[] CompTable =
    {
        ("Ember Duel", new[] { "Pike", "Gale", "Kiln", "Spark", "Cinder", "Fang", "Pyre" }),
        ("Tidal Wall", new[] { "Brick", "Undertow", "Bastion", "Kiln", "Rill", "Gale", "Mire" }),
        ("Shade Arcane", new[] { "Mire", "Vesper", "Lantern", "Wisp", "Rill", "Oracle", "Pyre" }),
        ("Feral Pack", new[] { "Alpha", "Thorn", "Pike", "Marrow", "Fang", "Cinder", "Spark" }),
        ("Bulwark Fort", new[] { "Brick", "Undertow", "Alpha", "Bastion", "Pike", "Kiln", "Ward" }),
        ("Duelist Blades", new[] { "Pike", "Mire", "Marrow", "Gale", "Fang", "Spark", "Vesper" }),
        ("Sentinel Arcane", new[] { "Brick", "Bastion", "Thorn", "Ward", "Lantern", "Rill", "Oracle" }),
        ("Night Shade", new[] { "Thorn", "Marrow", "Mire", "Cinder", "Vesper", "Wisp", "Oracle" }),
    };

    static readonly Dictionary<int, (float hp, float damage, float attackSpeed)> StatsByCost = new Dictionary<int, (float, float, float)>
    {
        { 1, (550f, 45f, 0.65f) },
        { 2, (700f, 60f, 0.70f) },
        { 3, (900f, 80f, 0.75f) },
    };

    [MenuItem("Lobby/Build Starter Data and Scene")]
    public static void BuildFromMenu()
    {
        if (AssetDatabase.LoadAssetAtPath<DataSet>(DataSetPath) != null)
        {
            bool replace = EditorUtility.DisplayDialog("Starter data already exists",
                "This will overwrite every asset in Assets/Data with the starter values. Any tuning you did there will be lost.",
                "Overwrite", "Cancel");
            if (!replace) return;
        }
        Build();
    }

    [MenuItem("Lobby/Run Console Test")]
    public static void RunConsoleTestFromMenu()
    {
        var data = AssetDatabase.LoadAssetAtPath<DataSet>(DataSetPath);
        if (data == null)
        {
            Debug.LogError("No DataSet found. Run Lobby > Build Starter Data and Scene first.");
            return;
        }
        Debug.Log(ConsoleSimReport.Run(data, new SimConfig(), 3, 4, "Shade", 1, -70f));
    }

    public static void BuildFromCommandLine()
    {
        if (AssetDatabase.LoadAssetAtPath<DataSet>(DataSetPath) == null)
        {
            Build();
        }
        RunConsoleTestFromMenu();
    }

    static void Build()
    {
        EnsureFolder("Assets", "Data");
        EnsureFolder(DataFolder, "Traits");
        EnsureFolder(DataFolder, "Units");
        EnsureFolder(DataFolder, "Comps");
        EnsureFolder("Assets", "Scenes");

        var dataSet = CreateOrReplace<DataSet>(DataSetPath);
        dataSet.traits.Clear();
        dataSet.units.Clear();
        dataSet.comps.Clear();

        var traits = new Dictionary<string, TraitData>();
        foreach (var row in TraitTable)
        {
            var trait = CreateOrReplace<TraitData>(DataFolder + "/Traits/" + row.name + ".asset");
            trait.traitName = row.name;
            ColorUtility.TryParseHtmlString(row.hex, out trait.color);
            trait.breakpoints = new List<int>(row.breakpoints);
            trait.bonuses = new List<float>(row.bonuses);
            EditorUtility.SetDirty(trait);
            traits[row.name] = trait;
            dataSet.traits.Add(trait);
        }

        var units = new Dictionary<string, UnitData>();
        foreach (var row in UnitTable)
        {
            var unit = CreateOrReplace<UnitData>(DataFolder + "/Units/" + row.name + ".asset");
            var stats = StatsByCost[row.cost];
            unit.unitName = row.name;
            unit.cost = row.cost;
            unit.hp = stats.hp;
            unit.damage = stats.damage;
            unit.attackSpeed = stats.attackSpeed;
            unit.traits = new List<TraitData>();
            foreach (string traitName in row.traits)
            {
                unit.traits.Add(traits[traitName]);
            }
            unit.color = traits[row.traits[0]].color;
            EditorUtility.SetDirty(unit);
            units[row.name] = unit;
            dataSet.units.Add(unit);
        }

        foreach (var row in CompTable)
        {
            var comp = CreateOrReplace<CompData>(DataFolder + "/Comps/" + row.name + ".asset");
            comp.compName = row.name;
            comp.slots = new List<CompSlot>();
            for (int i = 0; i < row.units.Length; i++)
            {
                comp.slots.Add(new CompSlot { unit = units[row.units[i]], hex = new Vector2Int(i % 4, i / 4) });
            }
            EditorUtility.SetDirty(comp);
            dataSet.comps.Add(comp);
        }

        EditorUtility.SetDirty(dataSet);
        AssetDatabase.SaveAssets();
        BuildScene(dataSet);
        Debug.Log("Built " + dataSet.traits.Count + " traits, " + dataSet.units.Count + " units, " + dataSet.comps.Count + " comps and " + ScenePath);
    }

    static void BuildScene(DataSet dataSet)
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        var test = Object.FindFirstObjectByType<ConsoleSimTest>();
        if (test == null)
        {
            test = new GameObject("ConsoleSimTest").AddComponent<ConsoleSimTest>();
        }
        test.data = dataSet;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    static T CreateOrReplace<T>(string path) where T : ScriptableObject
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing;
        var created = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(created, path);
        return created;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
