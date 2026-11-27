using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float speed = 50f; // derajat per detik

    void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f, Space.Self);
    }
}