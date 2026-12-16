using System;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.InputSystem;
public class BoidMovement : MonoBehaviour
{
    private Vector3 wanderDir;
    private Vector3 finalDir;
    private float sphereRadius;

    [Header("Toggle Boid behaviors")]
     public bool useAlignment = true;
     public bool useCohesion = true;
     public bool useSeparation = true;
  
    [SerializeField] private float overlapRadius = 5;
    [SerializeField] private float separationDistance = 2f;
    [SerializeField] private SphereCollider sphere;
    [SerializeField] private float speed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private LayerMask wallMask;

    [Header("Wall Avoidance")]
    [SerializeField] private float lookAheadDistance;

    void Start()
    {
        sphereRadius = sphere.radius * transform.localScale.x;
    }

    void Update()
    {
        // Get nearby boids
        Collider[] neighbors = Physics.OverlapSphere(transform.position, overlapRadius);

        // Compute behavior vectors
        Vector3 avoidanceVector = GetAvoidance();
        Vector3 wanderVector = Wander();
        Vector3 alignmentVector = useAlignment ? ComputeAlignment(neighbors) : Vector3.zero;
        Vector3 cohesionVector = useCohesion ? ComputeCohesion(neighbors) : Vector3.zero;
        Vector3 separationVector = useSeparation ? ComputeSeparation(neighbors) : Vector3.zero;

        // Toggle behaviors with number keys
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            useAlignment = !useAlignment;
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            useCohesion = !useCohesion;
        }        

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            useSeparation = !useSeparation;
        }

        // Scale avoidance vector to have a stronger influence when close to walls
        Vector3 avoidance = avoidanceVector.magnitude > 0.1f ? avoidanceVector.normalized * 5f : Vector3.zero;

        finalDir = alignmentVector + cohesionVector + separationVector + wanderVector * 0.5f + avoidance;

        if (finalDir == Vector3.zero)
            finalDir = transform.forward;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(finalDir), turnSpeed * Time.deltaTime);
        transform.position += transform.forward * speed * Time.deltaTime;

    }

    Vector3 GetAvoidance()
    {
        Vector3 avoidance = Vector3.zero;

        // Sample directions around the boid (forward, diagonals, right/left, up/down) to check for walls in multiple directions
        Vector3[] directions = {
        transform.forward,
        Quaternion.AngleAxis( 45f, transform.up)    * transform.forward,
        Quaternion.AngleAxis(-45f, transform.up)    * transform.forward,
        Quaternion.AngleAxis( 45f, transform.right) * transform.forward,
        Quaternion.AngleAxis(-45f, transform.right) * transform.forward,
        Quaternion.AngleAxis( 45f, transform.up) * Quaternion.AngleAxis( 45f, transform.right) * transform.forward,
        Quaternion.AngleAxis( 45f, transform.up) * Quaternion.AngleAxis(-45f, transform.right) * transform.forward,
        Quaternion.AngleAxis(-45f, transform.up) * Quaternion.AngleAxis( 45f, transform.right) * transform.forward,
        Quaternion.AngleAxis(-45f, transform.up) * Quaternion.AngleAxis(-45f, transform.right) * transform.forward,
        transform.right,
        -transform.right,
        transform.up,
        -transform.up
        };

        // Check each vector and add its scaled vector to avoidance to create a new avoidance vector
        foreach (var dir in directions)
        {
            RaycastHit hit;
            if (Physics.SphereCast(transform.position, sphereRadius, dir, out hit, lookAheadDistance, wallMask))
            {
                float strength = 1f - (hit.distance / lookAheadDistance);
                avoidance += hit.normal * strength;
            }
        }

        return avoidance;
    }
    Vector3 Wander()
    {
        // Add small random offset to the wander direction
        wanderDir += new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * 0.2f;
        wanderDir = wanderDir.normalized;
        return wanderDir;
    }

    Vector3 ComputeAlignment(Collider[] neighbors)
    {
        Vector3 averageDir = Vector3.zero;
        // Average the forward directions of nearby boids
        foreach (var collider in neighbors)
        {
            if (collider.gameObject != gameObject && collider.CompareTag("Boid"))
                averageDir += collider.transform.forward;
        }
        return averageDir.normalized;
    }

    Vector3 ComputeCohesion(Collider[] neighbors)
    {
        Vector3 centerOfMass = Vector3.zero;
        int count = 0;
        // Average the positions of nearby boids to find the center of mass, then return a vector towards it
        foreach (var collider in neighbors)
        {
            if (collider.gameObject != gameObject && collider.CompareTag("Boid"))
            {
                centerOfMass += collider.transform.position;
                count++;
            }
        }
        if (count > 0)
        {
            centerOfMass /= count;
            return (centerOfMass - transform.position).normalized;
        }
        return Vector3.zero;
    }

    Vector3 ComputeSeparation(Collider[] neighbors)
    {
        Vector3 separation = Vector3.zero;
        // For each nearby boid, if it's within the separation distance, add a repulsion vector that is stronger the closer they are
        foreach (var collider in neighbors)
        {
            if (collider.gameObject != gameObject && collider.CompareTag("Boid"))
            {
                Vector3 fromNeighbor = transform.position - collider.transform.position;
                if (fromNeighbor.magnitude < separationDistance)
                    separation += fromNeighbor.normalized / fromNeighbor.magnitude; // stronger repulsion the closer they are
            }
        }
        return separation;
    }

}