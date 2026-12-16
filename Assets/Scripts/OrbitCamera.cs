using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Orbit Settings")]
    [SerializeField] private float distance = 20f;
    [SerializeField] private float height = 10f;
    [SerializeField] private float rotationSpeed = 10f;

    private float angle;

    void Update()
    {
        if (target == null) return;

        // Slowly increase angle over time
        angle += rotationSpeed * Time.deltaTime;

        // Convert angle to position around target
        float rad = angle * Mathf.Deg2Rad;

        float x = Mathf.Cos(rad) * distance;
        float z = Mathf.Sin(rad) * distance;

        Vector3 newPos = target.position + new Vector3(x, height, z);

        transform.position = newPos;

        // Always look at the center 
        transform.LookAt(target.position);
    }
}