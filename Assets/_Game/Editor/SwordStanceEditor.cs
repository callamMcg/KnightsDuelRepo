using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/* Shows a stance on a fighter in the Scene view, where the sword and shield positions can be dragged
 * Warns about positions that the arms can't reach
 */
[CustomEditor(typeof(SwordStance))]
public class SwordStanceEditor : Editor
{
    //The corners of an area, in the order that the Inspector shows them
    static readonly string[] cornerNames = { "Top left", "Top right", "Bottom left", "Bottom right" };
    static readonly Vector2[] cornerPlaces = { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) };
    static readonly string[] handNames = { "Sword", "Shield" };

    static readonly Color swordColour = new Color(0.3f, 0.85f, 1);
    static readonly Color shieldColour = new Color(1, 0.75f, 0.2f);

    //The grid that shows an area
    const int gridLines = 4;
    const int gridSteps = 12;

    //Stays the same when another stance is selected
    static bool isEditing;
    static bool onShield;
    static int corner;

    private readonly List<FighterDefinition> fighters = new List<FighterDefinition>();
    private int fighter;
    private StancePreview preview;

    void OnEnable()
    {
        FindFighters();
        SceneView.duringSceneGui += OnSceneView;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        Undo.undoRedoPerformed += SceneView.RepaintAll;
        SceneView.RepaintAll();
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneView;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        Undo.undoRedoPerformed -= SceneView.RepaintAll;
        RemovePreview();
    }

    //Find every fighter, and start with one that uses this stance
    void FindFighters()
    {
        string stancePath = AssetDatabase.GetAssetPath(target);
        foreach (string guid in AssetDatabase.FindAssets("t:FighterDefinition"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            FighterDefinition found = AssetDatabase.LoadAssetAtPath<FighterDefinition>(path);
            if (found == null || found.GetPrefab() == null) continue;

            if (System.Array.IndexOf(AssetDatabase.GetDependencies(path, false), stancePath) >= 0)
                fighters.Insert(0, found);
            else
                fighters.Add(found);
        }
    }

    #region Inspector
    public override void OnInspectorGUI()
    {
        EditorGUI.BeginChangeCheck();
        if (fighters.Count > 0)
        {
            DrawSceneTools();
            SwordController prefab = fighters[fighter].GetPrefab();
            SwordStance stance = (SwordStance)target;
            DrawWarning(handNames[0], prefab.MakeSwordArm(), stance.GetSwordPositions());
            DrawWarning(handNames[1], prefab.MakeShieldArm(), stance.GetShieldPositions());
            EditorGUILayout.Space();
        }
        DrawDefaultInspector();
        if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();
    }

    void DrawSceneTools()
    {
        EditorGUI.BeginDisabledGroup(EditorApplication.isPlayingOrWillChangePlaymode);
        if (GUILayout.Button(isEditing ? "Stop editing in Scene view" : "Edit in Scene view"))
        {
            isEditing = !isEditing;
            if (isEditing) LookAtFighter();
            SceneView.RepaintAll();
            //Start drawing the Inspector again, because it has other buttons now
            GUIUtility.ExitGUI();
        }
        EditorGUI.EndDisabledGroup();
        if (!isEditing) return;

        string[] names = new string[fighters.Count];
        for (int i = 0; i < names.Length; i++) names[i] = fighters[i].name;
        fighter = EditorGUILayout.Popup("Shown on", fighter, names);
        onShield = GUILayout.Toolbar(onShield ? 1 : 0, handNames) == 1;
        corner = GUILayout.SelectionGrid(corner, cornerNames, 2);
        EditorGUILayout.HelpBox("In the Scene view, click a corner to choose it. Press W to move it and E to turn it."
            + " Each ring changes one of the three Rotation numbers. Left and right are the fighter's own.", MessageType.Info);
    }

    //Name the corners that the arm can't reach, or say that it's somewhere in between
    void DrawWarning(string hand, FighterArm arm, HandPositions area)
    {
        string message = "";
        for (int i = 0; i < cornerPlaces.Length; i++)
        {
            ArmMiss miss = arm.GetMiss(area, cornerPlaces[i]);
            if (!miss.IsReached()) message += "\n" + cornerNames[i] + ": " + Describe(miss);
        }

        if (message == "" && !ReachesEverything(arm, area))
            message = "\nSomewhere between the corners. The red lines in the Scene view show where";
        if (message != "")
            EditorGUILayout.HelpBox(hand + ": out of reach" + message, MessageType.Warning);
    }

    static bool ReachesEverything(FighterArm arm, HandPositions area)
    {
        for (int x = 0; x <= gridSteps; x++)
            for (int y = 0; y <= gridSteps; y++)
                if (!arm.GetMiss(area, new Vector2(x, y) / gridSteps).IsReached())
                    return false;
        return true;
    }

    static string Describe(ArmMiss miss)
    {
        string distance = "the hand stays " + (miss.distance * 100).ToString("0") + " cm away";
        string angle = "the wrist stays " + miss.angle.ToString("0") + "° away";
        if (miss.distance < ArmMiss.maxDistance) return angle;
        if (miss.angle < ArmMiss.maxAngle) return distance;
        return distance + ", " + angle;
    }
    #endregion

    #region Scene view
    /* ON SCENE VIEW
     * 1 - Show the fighter, with both hands in the corner that's chosen
     * 2 - Keep the stance selected when something behind the handles is clicked
     * 3 - Draw both areas, and the handle of the corner that's chosen
     */
    void OnSceneView(SceneView view)
    {
        if (!CanShow())
        {
            RemovePreview();
            return;
        }

        //1
        if (preview == null || !preview.IsThere() || preview.Fighter != fighters[fighter])
        {
            RemovePreview();
            GetStart(out Vector3 position, out Quaternion rotation);
            preview = new StancePreview(fighters[fighter], position, rotation);
        }
        SwordStance stance = (SwordStance)target;
        preview.Show(stance, cornerPlaces[corner]);

        //2
        int background = GUIUtility.GetControlID(FocusType.Passive);
        if (Event.current.type == EventType.Layout) HandleUtility.AddDefaultControl(background);

        //3
        DrawArea(preview.SwordArm, stance.GetSwordPositions(), false, swordColour);
        DrawArea(preview.ShieldArm, stance.GetShieldPositions(), true, shieldColour);
        if (onShield) DrawHandle(preview.ShieldArm, GetCorners(stance.GetShieldPositions())[corner]);
        else DrawHandle(preview.SwordArm, GetCorners(stance.GetSwordPositions())[corner]);
    }

    //Not during the game, and not while a prefab is open
    bool CanShow()
    {
        return isEditing && target != null && fighters.Count > 0
            && !EditorApplication.isPlayingOrWillChangePlaymode
            && StageUtility.GetCurrentStage() == StageUtility.GetMainStage();
    }

    void OnPlayModeChanged(PlayModeStateChange change) { RemovePreview(); }

    void RemovePreview()
    {
        if (preview != null) preview.Remove();
        preview = null;
    }

    //Where player one starts if the arena is open
    static void GetStart(out Vector3 position, out Quaternion rotation)
    {
        MatchSetup match = FindFirstObjectByType<MatchSetup>();
        Transform start = match != null ? match.GetPlayerOneStart() : null;
        position = start != null ? start.position : Vector3.zero;
        rotation = start != null ? start.rotation : Quaternion.identity;
    }

    //Look over the fighter's right shoulder, so that left and right are the same as for the player
    static void LookAtFighter()
    {
        StageUtility.GoToMainStage();
        SceneView view = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView : EditorWindow.GetWindow<SceneView>();
        GetStart(out Vector3 position, out Quaternion rotation);
        view.LookAt(position + Vector3.up * 1.6f, rotation * Quaternion.Euler(20, -35, 0), 1.5f);
    }

    static HandPosition[] GetCorners(HandPositions area)
    {
        return new HandPosition[] { area.topLeft, area.topRight, area.bottomLeft, area.bottomRight };
    }

    /* DRAW AREA
     * 1 - Draw a grid over everywhere the hand can go. It's red where the arm can't reach
     * 2 - Draw the way each corner points
     * 3 - Draw a ball on each corner that chooses it when it's clicked
     */
    void DrawArea(FighterArm arm, HandPositions area, bool isShield, Color colour)
    {
        //1
        for (int line = 0; line <= gridLines && Event.current.type == EventType.Repaint; line++)
        {
            float across = line / (float)gridLines;
            for (int step = 0; step < gridSteps; step++)
            {
                float from = step / (float)gridSteps;
                float to = (step + 1) / (float)gridSteps;
                DrawLine(arm, area, new Vector2(from, across), new Vector2(to, across), colour);
                DrawLine(arm, area, new Vector2(across, from), new Vector2(across, to), colour);
            }
        }

        HandPosition[] corners = GetCorners(area);
        for (int i = 0; i < corners.Length; i++)
        {
            ArmMiss miss = arm.GetMiss(area, cornerPlaces[i]);
            Vector3 position = arm.ToWorld(corners[i].position);
            Handles.color = miss.IsReached() ? colour : Color.red;

            //2
            Vector3 pointing = preview.Rotation * Quaternion.Euler(corners[i].rotation) * Vector3.forward;
            Handles.DrawLine(position, position + pointing * 0.3f);
            string label = handNames[isShield ? 1 : 0] + " " + cornerNames[i].ToLower();
            Handles.Label(position, miss.IsReached() ? label : label + "\n" + Describe(miss));

            //3
            float size = HandleUtility.GetHandleSize(position) * 0.15f;
            if (isShield == onShield && i == corner) continue;
            if (!Handles.Button(position, Quaternion.identity, size, size, Handles.SphereHandleCap)) continue;
            onShield = isShield;
            corner = i;
            Repaint();
        }
    }

    static void DrawLine(FighterArm arm, HandPositions area, Vector2 from, Vector2 to, Color colour)
    {
        bool isReached = arm.GetMiss(area, from).IsReached() && arm.GetMiss(area, to).IsReached();
        Handles.color = isReached ? colour : Color.red;
        Handles.DrawLine(arm.ToWorld(area.GetPosition(from)), arm.ToWorld(area.GetPosition(to)));
    }

    //Drag a corner. With Unity's rotate tool it turns, and with any other tool it moves
    void DrawHandle(FighterArm arm, HandPosition chosen)
    {
        Vector3 world = arm.ToWorld(chosen.position);
        Vector3 position = chosen.position;
        Vector3 rotation = chosen.rotation;

        EditorGUI.BeginChangeCheck();
        if (Tools.current == Tool.Rotate)
            rotation = DrawRings(world, rotation);
        else
            position = arm.FromWorld(Handles.PositionHandle(world, preview.Rotation));
        if (!EditorGUI.EndChangeCheck()) return;

        Undo.RecordObject(target, "Change stance position");
        chosen.position = position;
        chosen.rotation = rotation;
        EditorUtility.SetDirty(target);
        Repaint();
    }

    //One ring for each number. A normal rotation handle could jump to other numbers for the same rotation,
    //and then the hand would turn another way round between the corners
    Vector3 DrawRings(Vector3 position, Vector3 rotation)
    {
        Quaternion turned = preview.Rotation * Quaternion.Euler(0, rotation.y, 0);
        Quaternion full = preview.Rotation * Quaternion.Euler(rotation);

        Vector3 change;
        change.x = DrawRing(position, full, turned * Vector3.right, Handles.xAxisColor, 1);
        change.y = DrawRing(position, full, preview.Rotation * Vector3.up, Handles.yAxisColor, 1.15f);
        change.z = DrawRing(position, full, full * Vector3.forward, Handles.zAxisColor, 0.85f);
        return rotation + change;
    }

    //How many degrees the ring was dragged
    static float DrawRing(Vector3 position, Quaternion rotation, Vector3 axis, Color colour, float size)
    {
        Handles.color = colour;
        Quaternion dragged = Handles.Disc(rotation, position, axis, HandleUtility.GetHandleSize(position) * size, false, EditorSnapSettings.rotate);
        //Not ==, because that ignores small turns
        if (dragged.Equals(rotation)) return 0;

        Quaternion change = dragged * Quaternion.Inverse(rotation);
        Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right);
        return Vector3.SignedAngle(side, change * side, axis);
    }
    #endregion
}
