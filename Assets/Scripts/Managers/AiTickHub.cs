using System.Collections;
using UnityEngine;

/// <summary>
/// Хаб тиков для AI. Рассылает GameEvents.AiTick(dt) каждые tickInterval секунд.
/// Автосоздаётся до загрузки первой сцены и не уничтожается при смене сцен.
/// </summary>
[DefaultExecutionOrder(-1000)]
public sealed class AiTickHub : MonoBehaviour
{
    [Min(0.02f)]
    [SerializeField] private float tickInterval = 0.1f;

    private Coroutine loop;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (loop == null) loop = StartCoroutine(Loop());
    }

    private void OnDisable()
    {
        if (loop != null)
        {
            StopCoroutine(loop);
            loop = null;
        }
    }

    private IEnumerator Loop()
    {
        var wait = new WaitForSeconds(tickInterval);
        while (true)
        {
            GameEvents.RaiseAiTick(tickInterval);
            yield return wait;
        }
    }

    /// <summary>
    /// Гарантируем наличие хаба в рантайме без необходимости класть префаб в сцену.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureExists()
    {
        // Да, это один-единственный допустимый Find* для бутстрапа.
        if (Object.FindObjectOfType<AiTickHub>() != null) return;

        var go = new GameObject("[AiTickHub]");
        go.AddComponent<AiTickHub>();
    }
}
