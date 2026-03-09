using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    Vector3 startingPosition;
    Quaternion startingRotation;

    // Start é chamado antes do primeiro Update
    void Start()
    {
        // Salva a posição e rotação iniciais do jogador quando a fase começa
        startingPosition = transform.position;
        startingRotation = transform.rotation;
    }

    private void OnCollisionEnter(Collision other)
    {
        // Se batermos em algo que não seja o chão e não seja a "Linha de Chegada" (Finish)
        if (other.gameObject.tag != "Ground" && other.gameObject.tag != "Finish" && other.gameObject.tag != "Player")
        {
            ResetPlayer();
        }
    }

    void ResetPlayer()
    {
        Debug.Log("Você bateu! Voltando para o começo...");
        
        // Retorna o jogador para a posição e rotação originais
        transform.position = startingPosition;
        transform.rotation = startingRotation;

        // Opcional: Se o seu jogador usar Rigidbody, zere a velocidade para ele não voltar "voando" ou derrapando
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
