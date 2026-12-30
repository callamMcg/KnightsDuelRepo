using UnityEditor;
using UnityEngine;

//A copy of a fighter in the Scene view, for showing a stance. It's hidden from the Hierarchy and never saved
public class StancePreview
{
    private readonly GameObject holder;

    public FighterDefinition Fighter { get; private set; }
    public FighterArm SwordArm { get; private set; }
    public FighterArm ShieldArm { get; private set; }

    /* STANCE PREVIEW
     * 1 - Make the copy inside a hidden object, so that the open scene doesn't count as changed
     * 2 - Hide every part of it
     * 3 - Turn its camera off, because it would draw over the Game view
     */
    public StancePreview(FighterDefinition fighter, Vector3 position, Quaternion rotation)
    {
        Fighter = fighter;

        //1
        holder = EditorUtility.CreateGameObjectWithHideFlags("Stance Preview", HideFlags.HideAndDontSave);
        SwordController copy = Object.Instantiate(fighter.GetPrefab(), position, rotation, holder.transform);

        //2
        foreach (Transform part in copy.GetComponentsInChildren<Transform>(true))
            part.gameObject.hideFlags = HideFlags.HideAndDontSave;

        //3
        foreach (Camera camera in copy.GetComponentsInChildren<Camera>(true))
            camera.enabled = false;

        SwordArm = copy.MakeSwordArm();
        ShieldArm = copy.MakeShieldArm();
        Rotation = rotation;
    }

    //The way the fighter faces
    public Quaternion Rotation { get; private set; }

    //Something else can have removed the copy
    public bool IsThere() { return holder != null; }

    public void Show(SwordStance stance, Vector2 place)
    {
        SwordArm.Show(stance.GetSwordPositions(), place);
        ShieldArm.Show(stance.GetShieldPositions(), place);
    }

    public void Remove()
    {
        if (holder != null) Object.DestroyImmediate(holder);
    }
}
