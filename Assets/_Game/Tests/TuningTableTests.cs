using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

//Uses the real fighters, so that the table can't lose a value when something is renamed. Nothing is changed
public class TuningTableTests
{
    List<FighterDefinition> fighters;
    TuningTable table;

    [SetUp]
    public void SetUp()
    {
        fighters = TuningTable.FindFighters();
        table = new TuningTable(fighters);
    }

    SerializedProperty Find(string section, string label, int fighter)
    {
        TuningTable.Section found = table.sections.Find(one => one.title == section);
        Assert.IsNotNull(found, "No section " + section);
        TuningTable.Row row = found.rows.Find(one => one.label.text == label);
        Assert.IsNotNull(row, "No row " + label);
        return row.values[fighter];
    }

    [Test]
    public void EveryFighterHasEveryValue()
    {
        Assert.Greater(fighters.Count, 0);
        foreach (TuningTable.Section section in table.sections)
        {
            Assert.Greater(section.rows.Count, 0, section.title);
            foreach (TuningTable.Row row in section.rows)
            {
                for (int i = 0; i < fighters.Count; i++)
                {
                    string name = section.title + ", " + row.label.text + ", " + fighters[i].name;
                    Assert.IsNotNull(row.values[i], name);
                    Assert.AreEqual(SerializedPropertyType.Float, row.values[i].propertyType, name);
                    Assert.GreaterOrEqual(row.values[i].floatValue, row.min, name);
                }
            }
        }
    }

    [Test]
    public void ValuesBelongToTheirFighter()
    {
        for (int i = 0; i < fighters.Count; i++)
        {
            Assert.AreEqual(fighters[i].GetStats().GetMaxHealth(), Find("Fighter", "Health", i).floatValue);
            Assert.AreEqual(fighters[i].GetBasicStance().GetDamage(), Find("Basic stance", "Damage", i).floatValue);
            Assert.AreEqual(fighters[i].GetHeldStance("Offensive").GetDamage(), Find("Offensive stance", "Damage", i).floatValue);
            Assert.AreEqual(fighters[i].GetHeldStance("Defensive").GetSwordPositions().delay, Find("Defensive stance", "Sword weight", i).floatValue);
            Assert.AreEqual(fighters[i].GetHelm().strength, Find("Armour", "Helmet: strength", i).floatValue);
        }
    }

    [Test]
    public void FightersWhoShareAnAssetShareItsValues()
    {
        for (int i = 1; i < fighters.Count; i++)
        {
            if (fighters[i].GetTiredStance() != fighters[0].GetTiredStance()) continue;
            Assert.AreSame(Find("Tired stance", "Damage", 0).serializedObject, Find("Tired stance", "Damage", i).serializedObject);
        }
    }
}
