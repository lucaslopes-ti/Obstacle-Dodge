using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] float xAngle = 0f;
    [SerializeField] float yAngle = 100f; // Rotação padrão em torno do eixo Y
    [SerializeField] float zAngle = 0f;

    // Update é chamado uma vez por frame
    void Update()
    {
        // Rotaciona suavemente independente da taxa de quadros (frame rate)
        transform.Rotate(xAngle * Time.deltaTime, yAngle * Time.deltaTime, zAngle * Time.deltaTime);
    }
}
