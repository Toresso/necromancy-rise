using System;
using UnityEngine;

/// <summary>
/// Централизованный реестр событий игры.
/// Без Find*, без зависимостей от сцены. Лёгкий и статичный.
/// </summary>
public static class GameEvents
{
    // Тики ИИ
    public static event Action<float> AiTick;

    // Волны/спавн
    public static event Action<int> WaveStarted;          // waveIndex
    public static event Action<int> WaveCompleted;        // waveIndex (после выдачи волны)
    public static event Action AllWavesCompleted;
    public static event Action<GameObject> EnemySpawned;  // инстанс врага

    // Рейзеры
    public static void RaiseAiTick(float dt) => AiTick?.Invoke(dt);
    public static void RaiseWaveStarted(int index) => WaveStarted?.Invoke(index);
    public static void RaiseWaveCompleted(int index) => WaveCompleted?.Invoke(index);
    public static void RaiseAllWavesCompleted() => AllWavesCompleted?.Invoke();
    public static void RaiseEnemySpawned(GameObject go) => EnemySpawned?.Invoke(go);
}
