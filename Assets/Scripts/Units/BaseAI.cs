using UnityEngine;

public class BaseAI : MonoBehaviour
{
    public float maxHealth = 10f; // Максимальное HP
    public float currentHealth; // Текущее HP
    public float damage = 10f; // Урон
    public float moveSpeed = 1f; // Скорость
    public float boundaryX = 10f; // Границы по X
    public float boundaryZ = 10f; // Границы по Z

    protected void StartBase()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth = Mathf.Max(0f, currentHealth - damage);
        Debug.Log(gameObject.name + " took damage: " + damage + ", Current health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Debug.Log(gameObject.name + " destroyed at: " + transform.position);
            Destroy(gameObject);
        }
    }

    protected void Move(Vector3 direction)
    {
        Vector3 movement = direction * moveSpeed * Time.deltaTime;
        transform.position += new Vector3(movement.x, 0f, movement.z);
    }

    protected void ClampToBoundaries()
    {
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, -boundaryX, boundaryX);
        clampedPosition.z = Mathf.Clamp(clampedPosition.z, -boundaryZ, boundaryZ);
        if (transform.position != clampedPosition)
        {
            transform.position = clampedPosition;
        }
    }
}