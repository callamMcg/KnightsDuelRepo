using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/* The values of every fighter that are worth tuning, in sections, with one column for each fighter
 * The values stay in the assets that they belong to. This finds them, and saves them there
 * Add a value by adding a row to one of the sections
 */
public class TuningTable
{
    //One value, for every fighter
    public class Row
    {
        public GUIContent label;
        //Lower than this would break the game
        public float min;
        //In the order of the fighters. Null for a fighter who doesn't have it
        public SerializedProperty[] values;
    }

    public class Section
    {
        public string title;
        public string note;
        //The asset of each fighter that the values are in
        public Object[] sources;
        public readonly List<Row> rows = new List<Row>();
    }

    //The armour that a fighter wears. The names are the ones in FighterDefinition and SwordController
    static readonly string[] pieces = { "helm", "brestPlate", "rShoulderPlate", "lShoulderPlate", "rBracer", "lBracer" };
    static readonly string[] pieceNames = { "Helmet", "Breastplate", "Right shoulder plate", "Left shoulder plate", "Right bracer", "Left bracer" };
    static readonly string[] partNames = { "Head", "Body", "Right upper arm", "Left upper arm", "Right forearm", "Left forearm" };

    const string nextMatch = "Changes count from the next match.";

    public readonly List<FighterDefinition> fighters;
    public readonly List<Section> sections = new List<Section>();

    //Every asset is only opened once, so that fighters who share one always show the same values
    private readonly Dictionary<Object, SerializedObject> opened = new Dictionary<Object, SerializedObject>();

    public TuningTable(List<FighterDefinition> fighters)
    {
        this.fighters = fighters;

        AddStats();
        AddStance("Basic stance", ForEach(fighter => fighter.GetBasicStance()));
        foreach (string action in GetHeldActions())
            AddStance(action + " stance", ForEach(fighter => fighter.GetHeldStance(action)));
        AddStance("Tired stance", ForEach(fighter => fighter.GetTiredStance()));
        AddArmour();
        AddBody();
    }

    //Every fighter that can be put in a match
    public static List<FighterDefinition> FindFighters()
    {
        List<FighterDefinition> found = new List<FighterDefinition>();
        foreach (string guid in AssetDatabase.FindAssets("t:FighterDefinition"))
        {
            FighterDefinition fighter = AssetDatabase.LoadAssetAtPath<FighterDefinition>(AssetDatabase.GUIDToAssetPath(guid));
            if (fighter != null && fighter.GetPrefab() != null) found.Add(fighter);
        }
        found.Sort((first, second) => string.CompareOrdinal(first.name, second.name));
        return found;
    }

    #region Sections
    void AddStats()
    {
        Object[] stats = ForEach(fighter => fighter.GetStats());
        Section section = AddSection("Fighter", "Changes count right away, except for the health. That counts from the next match.", stats);
        Add(section, "Health", "The damage that a fighter can take", "maxHealth", stats, 1);
        Add(section, "Stamina", "The most stamina that a fighter can have", "maxStamina", stats, 1);
        Add(section, "Stamina back per second", "How fast stamina recharges while it isn't being used", "staminaRechargeRate", stats);
        Add(section, "Tired below", "With less stamina than this, a fighter is forced into the tired stance", "minStamina", stats);
        Add(section, "Swing threshold", "How far the stick is pushed, from 0 to 1, before a swing costs stamina. A mouse always counts as 1", "swingThreshold", stats);
        Add(section, "Step length", "In metres", "stepDistance", stats);
        Add(section, "Step speed", "Higher gets to the end of a step sooner", "stepSpeed", stats);
        Add(section, "Stamina per step", "", "stepCost", stats);
        Add(section, "Turning speed", "How fast a fighter turns to keep facing the enemy", "lookSpeed", stats);
    }

    void AddStance(string title, Object[] stances)
    {
        Section section = AddSection(title, "Changes count the next time the stance is taken.", stances);
        Add(section, "Damage", "The damage of a normal swing, before armour. A slow touch deals half and a fast swing up to double", "damage", stances);
        Add(section, "Knockback", "How hard the sword knocks the enemy's sword or shield away", "force", stances);
        Add(section, "Swing speed", "How fast the stick moves both hands", "speed", stances);
        Add(section, "Sword weight", "How far the sword is behind the stick, in seconds. Higher feels heavier and smoother", "swordPositions.delay", stances);
        Add(section, "Shield weight", "How far the shield is behind the stick, in seconds. Higher feels heavier and smoother", "shieldPositions.delay", stances);
        Add(section, "Stamina per second", "What it costs to keep swinging", "swingCost", stances);
        Add(section, "Stamina pause", "How long after a swing or a step stamina starts to come back, in seconds", "staminaCooldown", stances);
    }

    void AddArmour()
    {
        Section section = AddSection("Armour", nextMatch, ForEach(fighter => fighter));
        for (int i = 0; i < pieces.Length; i++)
        {
            string end = FallsOff(pieces[i]) ? "before it falls off" : "before it is worn out. It doesn't fall off, but half as much damage again kills";
            Add(section, pieceNames[i] + ": health", "The damage it takes " + end + ". Hits get through once less than half is left", pieces[i] + ".max", section.sources, 1);
        }
        for (int i = 0; i < pieces.Length; i++)
            Add(section, pieceNames[i] + ": strength", "Damage is divided by this", pieces[i] + ".strength", section.sources, 0.01f);
    }

    //Everything that is in the prefab of the fighter
    void AddBody()
    {
        Object[] prefabs = ForEach(fighter => fighter.GetPrefab().gameObject);
        Object[] controllers = ForEach(fighter => fighter.GetPrefab());

        //A part whose armour never falls off can't be hit, so its health does nothing
        Section body = AddSection("Body", nextMatch, prefabs);
        for (int i = 0; i < pieces.Length; i++)
            if (FallsOff(pieces[i]))
                Add(body, partNames[i] + ": health", "The damage it takes once its armour is gone. Losing it kills", "maxHealth", Follow(Follow(controllers, pieces[i]), "body"));

        Section bounce = AddSection("Bounce off armour", nextMatch, prefabs);
        for (int i = 0; i < pieces.Length; i++)
            Add(bounce, pieceNames[i] + ": push", "How hard it pushes a sword that hits it away", "coefficiency", Follow(controllers, pieces[i]));
        for (int i = 0; i < pieces.Length; i++)
            Add(bounce, pieceNames[i] + ": time", "How long the attacker can't control their sword after hitting it, in seconds", "reboundTimer", Follow(controllers, pieces[i]));

        Section other = AddSection("Sword, shield and distance", nextMatch, prefabs);
        Add(other, "Normal blade speed", "How fast the tip has to move for normal damage, in metres per second. Lower makes every swing hurt more", "normalTipSpeed", Follow(controllers, "sword"), 0.1f);
        Add(other, "Sword clash time", "How long the enemy can't control their sword or shield after this sword hits it, in seconds", "reboundTimer", Follow(controllers, "sword"));
        Object[] shields = ForEach(fighter => fighter.GetPrefab().GetComponentInChildren<Shield>(true));
        Add(other, "Shield strength", "Knockback against the shield is divided by this", "shieldStr", shields, 0.01f);
        Add(other, "Shield push", "How hard the shield pushes a sword that hits it away", "coefficiency", shields);
        Add(other, "Closest step", "The closest to the enemy that a step can end, in metres. Above 2 the basic stance can hardly reach them", "maxDistance", controllers);
        Add(other, "Time to draw the sword", "How long the weapon is held up before the fight, in seconds", "readyTimerMax", controllers);
    }

    Section AddSection(string title, string note, Object[] sources)
    {
        Section section = new Section { title = title, note = note, sources = sources };
        sections.Add(section);
        return section;
    }

    void Add(Section section, string label, string tooltip, string path, Object[] targets, float min = 0)
    {
        SerializedProperty[] values = new SerializedProperty[targets.Length];
        for (int i = 0; i < targets.Length; i++) values[i] = Find(targets[i], path);
        section.rows.Add(new Row { label = new GUIContent(label, tooltip), min = min, values = values });
    }
    #endregion

    #region Finding
    Object[] ForEach(Func<FighterDefinition, Object> get)
    {
        Object[] found = new Object[fighters.Count];
        for (int i = 0; i < found.Length; i++) found[i] = get(fighters[i]);
        return found;
    }

    //What each of these has in one of its fields
    Object[] Follow(Object[] targets, string field)
    {
        Object[] found = new Object[targets.Length];
        for (int i = 0; i < found.Length; i++)
        {
            SerializedProperty property = Find(targets[i], field);
            if (property != null) found[i] = property.objectReferenceValue;
        }
        return found;
    }

    SerializedProperty Find(Object target, string path)
    {
        if (target == null) return null;
        if (!opened.ContainsKey(target)) opened.Add(target, new SerializedObject(target));
        return opened[target].FindProperty(path);
    }

    //Does any of the fighters have this armour in a way that can fall off
    bool FallsOff(string piece)
    {
        foreach (FighterDefinition fighter in fighters)
            if (Find(fighter, piece + ".breakable").boolValue) return true;
        return false;
    }

    //The buttons that any of the fighters has a stance for
    List<string> GetHeldActions()
    {
        List<string> actions = new List<string>();
        foreach (FighterDefinition fighter in fighters)
        {
            SerializedProperty stances = Find(fighter, "heldStances");
            for (int i = 0; i < stances.arraySize; i++)
            {
                string action = stances.GetArrayElementAtIndex(i).FindPropertyRelative("action").stringValue;
                if (!actions.Contains(action)) actions.Add(action);
            }
        }
        return actions;
    }
    #endregion

    #region Changing
    //Something can have been deleted or imported again. Then the table has to be made again
    public bool IsThere()
    {
        foreach (Object target in opened.Keys)
            if (target == null) return false;
        return true;
    }

    //Show what was changed somewhere else
    public void Refresh()
    {
        foreach (SerializedObject asset in opened.Values) asset.Update();
    }

    public void Apply()
    {
        foreach (SerializedObject asset in opened.Values) asset.ApplyModifiedProperties();
    }

    public bool IsSaved()
    {
        foreach (Object target in opened.Keys)
            if (target != null && EditorUtility.IsDirty(target)) return false;
        return true;
    }

    /* SAVE
     * 1 - Find everything that was changed. Saving can import an asset again, so this has to be done first
     * 2 - Save it. A prefab can only be saved as a whole
     */
    public void Save()
    {
        //1
        List<Object> assets = new List<Object>();
        HashSet<GameObject> prefabs = new HashSet<GameObject>();
        foreach (Object target in opened.Keys)
        {
            if (target == null || !EditorUtility.IsDirty(target)) continue;
            if (target is Component part) prefabs.Add(part.transform.root.gameObject);
            else assets.Add(target);
        }

        //2
        foreach (Object asset in assets) AssetDatabase.SaveAssetIfDirty(asset);
        foreach (GameObject prefab in prefabs) PrefabUtility.SavePrefabAsset(prefab);
    }
    #endregion
}
