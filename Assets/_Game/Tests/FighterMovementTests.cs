using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FighterMovementTests
{
    const float minDistance = 2;

    readonly List<Object> made = new List<Object>();
    SwordFighterStats stats;
    SwordGameMode arena;
    Transform enemyBody;
    FighterMovement enemy;
    Transform body;
    FighterMovement fighter;

    [SetUp]
    public void SetUp()
    {
        stats = ScriptableObject.CreateInstance<SwordFighterStats>();
        JsonUtility.FromJsonOverwrite("{\"stepDistance\":2,\"stepSpeed\":4}", stats);
        made.Add(stats);

        GameObject gameMode = new GameObject("Game Mode");
        made.Add(gameMode);
        arena = gameMode.AddComponent<SwordGameMode>();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (Object thing in made) Object.DestroyImmediate(thing);
        made.Clear();
    }

    Transform MakeBody(Vector3 position, Vector3 facing)
    {
        GameObject newBody = new GameObject("Body");
        made.Add(newBody);
        newBody.transform.position = position;
        newBody.transform.rotation = Quaternion.LookRotation(facing);
        return newBody.transform;
    }

    //Two fighters who face each other, like in a match
    void Face(float distance, float z = 3)
    {
        body = MakeBody(new Vector3(0, 0, z), Vector3.right);
        enemyBody = MakeBody(new Vector3(distance, 0, z), Vector3.left);
        fighter = new FighterMovement(body, stats, arena);
        enemy = new FighterMovement(enemyBody, stats, arena);
    }

    //Take a step, and be there right away
    static void Walk(Transform walker, FighterMovement movement, Vector2 direction, FighterMovement other)
    {
        movement.Step(direction, other, minDistance);
        walker.position = movement.Target;
    }

    float Distance() { return Vector3.Distance(fighter.Target, enemy.Target); }

    [Test]
    public void StepGoesTheWholeWayWhenThereIsRoom()
    {
        Face(10);
        fighter.Step(Vector2.up, enemy, minDistance);
        Assert.AreEqual(8, Distance(), 0.001f);
    }

    [Test]
    public void StepStopsAtTheMinimumDistance([Values(2.1f, 2.5f, 3f, 3.9f)] float start)
    {
        Face(start);
        fighter.Step(Vector2.up, enemy, minDistance);
        Assert.AreEqual(minDistance, Distance(), 0.001f);
    }

    [Test]
    public void SteppingTowardsEachOtherStopsAtTheMinimumDistance()
    {
        Face(5);
        fighter.Step(Vector2.up, enemy, minDistance);
        enemy.Step(Vector2.up, fighter, minDistance);
        Assert.AreEqual(minDistance, Distance(), 0.001f);
    }

    //Also when the enemy steps back, because it takes them a while to get there
    [Test]
    public void StepDoesNotOvertakeAnEnemyWhoStepsBack()
    {
        Face(2.5f);
        enemy.Step(Vector2.down, fighter, minDistance);
        fighter.Step(Vector2.up, enemy, minDistance);
        Assert.AreEqual(minDistance, Vector3.Distance(fighter.Target, enemyBody.position), 0.001f);
    }

    //A fighter who was knocked too close can still step back and around the enemy, but not closer
    [Test]
    public void OnlyStepsAwayOrAroundWhenTooClose()
    {
        Face(1);
        fighter.Step(Vector2.up, enemy, minDistance);
        Assert.AreEqual(1, Distance(), 0.001f);

        fighter.Step(Vector2.down, enemy, minDistance);
        Assert.AreEqual(3, Distance(), 0.001f);

        fighter.Step(Vector2.right, enemy, minDistance);
        Assert.AreEqual(2, Vector3.Distance(fighter.Target, body.position), 0.001f);
        Assert.Greater(Distance(), 1);
    }

    //At the wall of the arena too, where a part of the step is lost
    [Test]
    public void NoStepsEndTooClose([Values(3f, 10.9f, -3.9f)] float z)
    {
        for (int angle = 0; angle < 360; angle += 15)
        {
            Face(4, z);
            Vector2 direction = Quaternion.Euler(0, 0, angle) * Vector2.up;
            for (int i = 0; i < 40; i++)
            {
                Walk(body, fighter, direction, enemy);
                Assert.Greater(Distance(), minDistance - 0.02f, "Step " + i + " at " + angle + " degrees");
            }
        }
    }

    //The wall stops the part of the step that goes around the enemy
    [Test]
    public void WallDoesNotPushAStepTowardsTheEnemy()
    {
        Face(4);
        body.position = new Vector3(-15.4f, 0, 10.96f);
        enemyBody.position = new Vector3(-17.1f, 0, 9.85f);
        body.rotation = Quaternion.LookRotation(enemyBody.position - body.position);
        enemy = new FighterMovement(enemyBody, stats, arena);

        for (int angle = 0; angle < 360; angle += 5)
        {
            fighter.Step(Quaternion.Euler(0, 0, angle) * Vector2.up, enemy, minDistance);
            Assert.Greater(Distance(), minDistance - 0.02f, "Step at " + angle + " degrees");
        }
    }
}
