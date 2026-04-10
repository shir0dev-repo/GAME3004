using UnityEngine;

public class CircleMover : MonoBehaviour
{
    public float Radius = 1.0f;
    public Vector3 Center;

    private void Update()
    {
        transform.position = Center + new Vector3(Mathf.Sin(Time.time), Mathf.Cos(Time.time), 0.0f) * Radius;
    }
}
