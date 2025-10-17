using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public EnemySpawner enemySpawner; // Ссылка на спавнер для управления раздражением

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Если уже есть singleton, удаляем дубликат
        }
    }

    void Update()
    {
        // Твоя логика ввода (Space+Shift для раздражения)
        if (Input.GetKeyDown(KeyCode.Space) && Input.GetKey(KeyCode.LeftShift))
        {
            if (enemySpawner != null)
            {
                enemySpawner.IncreaseIrritation();
                Debug.Log("GameManager: Irritation increased to: " + enemySpawner.irritationLevel);
            }
            else
            {
                Debug.LogWarning("EnemySpawner не привязан к GameManager!");
            }
        }
    }
}