using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform target; // Asigna aquí el Player
    public float speed = 2f;

    void Update()
    {
        if (target == null) return;
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }
}
