using UnityEngine;

public class BoidUI : MonoBehaviour
{
    private BoidMovement referenceBoid;

    void OnGUI()
    {
        if (referenceBoid == null)
            referenceBoid = FindFirstObjectByType<BoidMovement>();

        GUI.Label(new Rect(10, 10, 200, 25), "1 - Alignment:  " + (referenceBoid.useAlignment ? "ON" : "OFF"));
        GUI.Label(new Rect(10, 35, 200, 25), "2 - Cohesion:   " + (referenceBoid.useCohesion ? "ON" : "OFF"));
        GUI.Label(new Rect(10, 60, 200, 25), "3 - Separation: " + (referenceBoid.useSeparation ? "ON" : "OFF"));
    }
}