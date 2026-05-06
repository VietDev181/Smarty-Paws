using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform ballsParent;

    [Header("Spawn")]
    [SerializeField] private int minBalls = 5;
    [SerializeField] private int maxBalls = 6;
    [SerializeField] private float minSpawnRadius = 4f;
    [SerializeField] private float maxSpawnRadius = 7f;
    [SerializeField] private float minBallDistance = 2.2f;
    [SerializeField] private float ballScale = 0.7f;

    private readonly List<Ball> spawnedBalls = new List<Ball>();
    private Ball minBall;
    private bool isAnimating;

    private IGameService gameService;
    private IAudioService audioService;

    public void Initialize(IGameService service, IAudioService audio)
    {
        gameService = service;
        audioService = audio;
    }

    public void SpawnRound()
    {
        ClearBalls();

        int count = Random.Range(minBalls, maxBalls + 1);
        var entries = GenerateUniqueExpressions(count);

        int minIndex = 0;
        for (int i = 1; i < entries.Count; i++)
        {
            if (entries[i].result < entries[minIndex].result) minIndex = i;
        }

        Vector3 center = playerTransform != null ? playerTransform.position : Vector3.zero;
        Transform parent = ballsParent != null ? ballsParent : transform;
        var positions = GenerateRandomPositions(center, entries.Count);

        for (int i = 0; i < entries.Count; i++)
        {
            GameObject go = Instantiate(ballPrefab, positions[i], Quaternion.identity, parent);
            go.transform.localScale = Vector3.one * ballScale;

            Ball ball = go.GetComponent<Ball>();
            if (ball == null) ball = go.AddComponent<Ball>();
            ball.Setup(entries[i].expression, entries[i].result);
            ball.OnClicked += HandleBallClicked;

            spawnedBalls.Add(ball);
            if (i == minIndex) minBall = ball;
        }
    }

    public void ClearBalls()
    {
        for (int i = 0; i < spawnedBalls.Count; i++)
        {
            if (spawnedBalls[i] != null)
            {
                spawnedBalls[i].OnClicked -= HandleBallClicked;
                Destroy(spawnedBalls[i].gameObject);
            }
        }
        spawnedBalls.Clear();
        minBall = null;
    }

    private void HandleBallClicked(Ball ball)
    {
        if (isAnimating) return;
        if (gameService == null || gameService.StateMachine == null) return;
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing) return;

        audioService?.PlayClickSFX();

        if (ball == minBall)
        {
            gameService.AddScore(1);
            AnimateRoundEnd(ball);
        }
        else
        {
            ball.PlayWrongAnimation();
            gameService.LoseLife();
        }
    }

    private void AnimateRoundEnd(Ball clicked)
    {
        isAnimating = true;
        foreach (var b in spawnedBalls)
        {
            if (b != null) b.Disable();
        }

        int total = spawnedBalls.Count;
        int[] done = new int[] { 0 };
        System.Action onOne = () =>
        {
            done[0]++;
            if (done[0] >= total)
            {
                isAnimating = false;
                SpawnRound();
            }
        };

        var snapshot = new List<Ball>(spawnedBalls);
        foreach (var b in snapshot)
        {
            if (b == null) { onOne(); continue; }
            if (b == clicked) b.PlayCorrectAnimation(onOne);
            else b.PlayFadeOutAnimation(onOne);
        }
    }

    private List<Vector3> GenerateRandomPositions(Vector3 center, int count)
    {
        var positions = new List<Vector3>();
        int safety = 0;
        while (positions.Count < count && safety < 300)
        {
            safety++;
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float r = Random.Range(minSpawnRadius, maxSpawnRadius);
            Vector3 pos = center + new Vector3(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, 0f);

            bool ok = true;
            for (int i = 0; i < positions.Count; i++)
            {
                if (Vector3.Distance(positions[i], pos) < minBallDistance)
                {
                    ok = false;
                    break;
                }
            }
            if (ok) positions.Add(pos);
        }

        // Fallback: even circle if rejection sampling failed
        while (positions.Count < count)
        {
            float angle = (Mathf.PI * 2f) * (positions.Count / (float)count);
            positions.Add(center + new Vector3(Mathf.Cos(angle) * maxSpawnRadius, Mathf.Sin(angle) * maxSpawnRadius, 0f));
        }
        return positions;
    }

    private List<(string expression, int result)> GenerateUniqueExpressions(int count)
    {
        var list = new List<(string, int)>();
        var seen = new HashSet<int>();
        int safety = 0;
        while (list.Count < count && safety < 500)
        {
            safety++;
            var entry = GenerateExpression();
            if (seen.Contains(entry.result)) continue;
            seen.Add(entry.result);
            list.Add(entry);
        }
        return list;
    }

    private (string expression, int result) GenerateExpression()
    {
        int op = Random.Range(0, 4);
        int a, b, r;
        switch (op)
        {
            case 0:
                a = Random.Range(1, 20);
                b = Random.Range(1, 20);
                r = a + b;
                return ($"{a}+{b}", r);
            case 1:
                a = Random.Range(2, 30);
                b = Random.Range(1, a);
                r = a - b;
                return ($"{a}-{b}", r);
            case 2:
                a = Random.Range(1, 10);
                b = Random.Range(1, 10);
                r = a * b;
                return ($"{a}×{b}", r);
            default:
                b = Random.Range(1, 10);
                r = Random.Range(1, 10);
                a = b * r;
                return ($"{a}÷{b}", r);
        }
    }
}
