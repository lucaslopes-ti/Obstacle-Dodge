using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float xAngle = 0f;
    [SerializeField] float yAngle = 100f; // Default spin around Y axis
    [SerializeField] float zAngle = 0f;

    // Update is called once per frame
    void Update()
    {
        // Rotate smoothly regardless of frame rate
        transform.Rotate(xAngle * Time.deltaTime, yAngle * Time.deltaTime, zAngle * Time.deltaTime);
    }
}
