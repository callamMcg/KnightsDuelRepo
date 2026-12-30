using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/* Shows the values of all fighters next to each other, and changes them
 * Open it with Knights Duel > Tuning. TuningTable decides which values there are
 */
public class TuningWindow : EditorWindow
{
    const float labelWidth = 210;
    const float columnWidth = 130;
    const float gap = 6;

    private TuningTable table;
    private Vector2 scroll;
    //Titles of the sections that are folded. Unity remembers these when it compiles the scripts
    [SerializeField] List<string> folded = new List<string>();

    [MenuItem("Knights Duel/Tuning")]
    static void Open()
    {
        GetWindow<TuningWindow>("Tuning");
    }

    void OnEnable() { Undo.undoRedoPerformed += Repaint; }
    void OnDisable() { Undo.undoRedoPerformed -= Repaint; }

    //A fighter can have got another stance or prefab
    void OnFocus() { table = null; }
    void OnProjectChange()
    {
        table = null;
        Repaint();
    }

    //Show changes that are made in the Inspector
    void OnInspectorUpdate() { Repaint(); }

    //Closing the window doesn't lose anything
    void OnDestroy() { new TuningTable(TuningTable.FindFighters()).Save(); }

    /* ON GUI
     * 1 - Find the values. Only before a new layout, because Unity needs the same controls until the next one
     * 2 - Show and change them
     */
    void OnGUI()
    {
        //1
        bool isLayout = Event.current.type == EventType.Layout;
        if (isLayout && (table == null || !table.IsThere()))
        {
            table = new TuningTable(TuningTable.FindFighters());
            //Wide enough for every fighter and the scroll bar
            minSize = new Vector2(GetColumn(new Rect(), table.fighters.Count).x + 25, 300);
        }
        if (table == null || !table.IsThere()) return;

        //2
        table.Refresh();
        DrawTop();
        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (TuningTable.Section section in table.sections) DrawSection(section);
        EditorGUILayout.EndScrollView();
        table.Apply();
    }

    //The save button and the names of the fighters
    void DrawTop()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        bool isSaved = table.IsSaved();
        EditorGUI.BeginDisabledGroup(isSaved);
        bool save = GUILayout.Button(isSaved ? "Saved" : "Save changes", EditorStyles.toolbarButton, GUILayout.Width(110));
        EditorGUI.EndDisabledGroup();
        GUILayout.Label("Hover over a name to see what it does", EditorStyles.miniLabel);
        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();

        Rect line = EditorGUILayout.GetControlRect();
        for (int i = 0; i < table.fighters.Count; i++)
            GUI.Label(GetColumn(line, i), table.fighters[i].name, EditorStyles.boldLabel);

        if (!save) return;
        table.Save();
        table = null;
        //Start drawing the window again, because saving can have imported the assets again
        GUIUtility.ExitGUI();
    }

    void DrawSection(TuningTable.Section section)
    {
        EditorGUILayout.Space();
        Rect line = EditorGUILayout.GetControlRect();
        bool wasOpen = !folded.Contains(section.title);
        bool isOpen = EditorGUI.Foldout(GetLabel(line), wasOpen, section.title, true, EditorStyles.foldoutHeader);
        for (int i = 0; i < section.sources.Length; i++) DrawSource(GetColumn(line, i), section.sources[i]);

        if (wasOpen && !isOpen) folded.Add(section.title);
        if (!wasOpen && isOpen) folded.Remove(section.title);
        if (!wasOpen) return;

        GUILayout.Label(section.note, EditorStyles.wordWrappedMiniLabel);
        if (IsShared(section)) GUILayout.Label("The fighters share these, so a change counts for all of them.", EditorStyles.wordWrappedMiniLabel);
        foreach (TuningTable.Row row in section.rows) DrawRow(row);
    }

    static bool IsShared(TuningTable.Section section)
    {
        for (int i = 1; i < section.sources.Length; i++)
            if (section.sources[i] != section.sources[0]) return false;
        return section.sources.Length > 1;
    }

    //A button that goes to the asset that the values are in
    static void DrawSource(Rect place, Object source)
    {
        EditorGUI.BeginDisabledGroup(source == null);
        GUIContent content = source != null ? new GUIContent(source.name, "Show this in the Project window and the Inspector") : new GUIContent("None");
        if (GUI.Button(place, content, EditorStyles.miniButton))
        {
            Selection.activeObject = source;
            EditorGUIUtility.PingObject(source);
        }
        EditorGUI.EndDisabledGroup();
    }

    static void DrawRow(TuningTable.Row row)
    {
        Rect line = EditorGUILayout.GetControlRect();
        GUI.Label(GetLabel(line), row.label);
        for (int i = 0; i < row.values.Length; i++)
        {
            SerializedProperty value = row.values[i];
            if (value == null)
            {
                GUI.Label(GetColumn(line, i), "-");
                continue;
            }

            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(GetColumn(line, i), value, GUIContent.none);
            if (EditorGUI.EndChangeCheck()) value.floatValue = Mathf.Max(value.floatValue, row.min);
        }
    }

    //The places on a line, so that everything of a fighter is in the same column
    static Rect GetLabel(Rect line) { return new Rect(line.x, line.y, labelWidth, line.height); }
    static Rect GetColumn(Rect line, int fighter)
    {
        return new Rect(line.x + labelWidth + gap + fighter * (columnWidth + gap), line.y, columnWidth, line.height);
    }
}
