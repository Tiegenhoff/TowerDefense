using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Pathing : MonoBehaviour
{
    // the path the enemy will follow
    private List<Vector3> path;
    private bool moving;
    private float pathDistance, distanceBeforeSegment, segmentLength;
    public float Progress { get; private set; }

    private Vector3 forwardSet = new Vector3(0, 0, -1);

    public float tileSpeed;

    // Every slowing turret owns one entry. The lowest multiplier wins.
    private Dictionary<SlowTurret, float> slows = new Dictionary<SlowTurret, float>();
    private Dictionary<LineAttackTurret, float> beamSlows = new Dictionary<LineAttackTurret, float>();
    private float frozenUntil;
    private float slowImmunityUntil;
    private int currentIndex;
    private float segmentElapsed;
    public void CleanseSlows(float immunitySeconds)
    {
        slows.Clear(); beamSlows.Clear(); frozenUntil = 0f;
        slowImmunityUntil = Mathf.Max(slowImmunityUntil, Time.time + Mathf.Max(0f, immunitySeconds));
    }
    public void Freeze(float duration) { if (Time.time < slowImmunityUntil) return; frozenUntil = Mathf.Max(frozenUntil, Time.time + duration); }
    public void SetBeamSlow(LineAttackTurret source, float multiplier) { if (source != null && Time.time >= slowImmunityUntil) beamSlows[source] = Mathf.Clamp(multiplier, .05f, 1f); }
    public void RemoveBeamSlow(LineAttackTurret source) { beamSlows.Remove(source); }

    public void SetSlow(SlowTurret source, float speedMultiplier)
    {
        if (source != null && Time.time >= slowImmunityUntil)
            slows[source] = Mathf.Clamp(speedMultiplier, 0.05f, 1f);
    }

    public void RemoveSlow(SlowTurret source)
    {
        slows.Remove(source);
    }

    private float CurrentSpeedMultiplier()
    {
        if (Time.time < frozenUntil) return 0f;
        float multiplier = 1f;
        foreach (float value in slows.Values)
            multiplier = Mathf.Min(multiplier, value);
        foreach (float value in beamSlows.Values) multiplier = Mathf.Min(multiplier, value);
        return multiplier * EnemyAbility.MovementMultiplier(transform.position);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void BeginPassage(List<Vector3> p)
    {
        path = p;
        if (p == null || p.Count < 2) { Debug.LogWarning("Enemy path needs at least two points.", this); return; }
        pathDistance = 0f; distanceBeforeSegment = 0f; Progress = 0f;
        for (int index = 1; index < p.Count; index++) pathDistance += Vector3.Distance(p[index - 1], p[index]);
        moving = true;
        currentIndex = 0; segmentElapsed = 0f;
        transform.position = p[0] + forwardSet;
        StartCoroutine(FollowPath());
    }

    public bool BeginPassageFrom(Pathing leader)
    {
        if (leader == null || !leader.moving || leader.path == null || leader.currentIndex >= leader.path.Count - 1) return false;
        path = leader.path; pathDistance = leader.pathDistance; distanceBeforeSegment = leader.distanceBeforeSegment;
        currentIndex = leader.currentIndex; segmentElapsed = leader.tileSpeed > 0f ? Mathf.Clamp01(leader.segmentElapsed / leader.tileSpeed) * Mathf.Max(.001f, tileSpeed) : 0f;
        Progress = leader.Progress; transform.position = leader.transform.position;
        moving = true; StartCoroutine(FollowPath()); return true;
    }

    private IEnumerator FollowPath()
    {
        int i = currentIndex;

        while (moving)
        {
            
            float elapsedTime = segmentElapsed;
            segmentLength = Vector3.Distance(path[i], path[i + 1]);
            


            while (elapsedTime < tileSpeed)
            {
                float t = elapsedTime / tileSpeed;

                transform.position = Vector3.Lerp(path[i] + forwardSet, path[i + 1] + forwardSet, t);
                Progress = pathDistance > 0f ? Mathf.Clamp01((distanceBeforeSegment + segmentLength * t) / pathDistance) : 0f;

                elapsedTime += Time.deltaTime * CurrentSpeedMultiplier();
                segmentElapsed = elapsedTime;
                yield return null;
            }

            distanceBeforeSegment += segmentLength;
            Progress = pathDistance > 0f ? Mathf.Clamp01(distanceBeforeSegment / pathDistance) : 1f;
            i++;
            currentIndex = i; segmentElapsed = 0f;
            transform.position = path[i] + forwardSet;
            
            // if at end
            if (i + 1 == path.Count)
                moving = false;
        }

        EnemyModifiers stats = GetComponent<EnemyModifiers>();
        if (stats != null && (stats.enemyHealth <= 0 || stats.IsDefeated))
            stats.Defeat();
        else
        {
            LevelPlay level = FindFirstObjectByType<LevelPlay>();
            if (level != null) level.LoseLives(stats != null ? Mathf.Max(0f, stats.enemyHealth) : 1f);
            Destroy(gameObject);
        }
        yield return null;
    }

}
