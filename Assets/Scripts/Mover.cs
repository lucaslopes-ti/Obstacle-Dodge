using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;

    // Start é chamado uma vez antes da primeira execução do Update após o MonoBehaviour ser criado
    void Start()
    {
        PrintInstructions();
    }

    // Update é chamado uma vez por frame
    void Update()
    {
        MovePlayer();
    }

    void PrintInstructions()
    {
        Debug.Log("Bem-vindo ao jogo!");
        Debug.Log("Mova seu jogador com WASD ou teclas direcionais.");
        Debug.Log("Não bata nas paredes!");
    }

    void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed;
        float zValue = Input.GetAxis("Vertical") * Time.deltaTime * moveSpeed;

        // Cria o vetor de movimento baseado no input (frente/trás e lados)
        Vector3 movement = new Vector3(xValue, 0f, zValue);

        // Caso haja uma câmera na cena, aplicamos a rotação dela no nosso movimento, ignorando o eixo Y (para não voar)
        if (Camera.main != null)
        {
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;

            camForward.y = 0;
            camRight.y = 0;

            camForward.Normalize();
            camRight.Normalize();

            // O movimento final será a junção da direção da câmera multiplicada pelas teclas que apertamos
            movement = (camForward * zValue) + (camRight * xValue);
        }

        // Space.World garante que nos movemos baseados no mundo, e não no fato do nosso próprio objeto estar rotacionado
        transform.Translate(movement, Space.World);
    }
}
