using UnityEngine;
using UnityEngine.InputSystem;

public class BoidCameraFollow : MonoBehaviour
{
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 2f;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private OrbitCamera orbitCamera;

    private Transform target;
    private bool following = false;

    void LateUpdate()
    {
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            if (following)
            {
                // Return to orbit
                target = null;
                following = false;
                orbitCamera.enabled = true;
            }
            else
            {
                // Pick a random boid
                BoidMovement[] boids = FindObjectsByType<BoidMovement>(FindObjectsSortMode.None);
                if (boids.Length > 0)
                {
                    target = boids[Random.Range(0, boids.Length)].transform;
                    following = true;
                    orbitCamera.enabled = false;
                }
            }
        }

        if (following && target != null)
        {
            Vector3 desiredPos = target.position - target.forward * distance + Vector3.up * height;
            transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
            transform.LookAt(target.position);
        }
    }
}