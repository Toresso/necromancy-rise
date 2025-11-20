using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Configs/WaveDef")]
public class WaveDef : ScriptableObject
{
    [Serializable]
    public class Wave
    {
        [Header("Timing")]
        public float delayBeforeWave = 2f;
        public float delayBetweenGroups = 1.5f;
        public float spawnInterval = 0.15f;

        [Header("Groups")]
        public int groups = 1;                  // сколько групп в волне
        public int countPerGroup = 5;           // базовое количество врагов в группе
        public int countPerGroupPerIrritation = 0; // добавка за уровень Irritation

        [Header("Enemy")]
        public GameObject enemyPrefab;
        public UnitConfig unitConfigOverride;   // можно подменить конфиг для этой волны

        [Header("Placement")]
        public float spreadRadius = 2f;         // разброс вокруг точки спавна

        [Header("Progression")]
        public int irritationGainAfterWave = 1; // насколько повысить раздражение после волны
    }

    public List<Wave> waves = new List<Wave>();
}
