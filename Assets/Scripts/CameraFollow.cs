using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target; // O que a câmera deve seguir (ex: o jogador)
    [SerializeField] float smoothSpeed = 5f; // Quão suave é o movimento da câmera
    [SerializeField] Vector3 offset; // A distância entre a câmera e o jogador

    // LateUpdate é chamado depois do Update. É melhor para câmeras porque garante que o jogador já se moveu neste frame.
    void LateUpdate()
    {
        if (target == null) return;

        // Calcula a nova posição baseada no jogador + o desvio (offset) virado na direção que o jogador está olhando
        Vector3 desiredPosition = target.position + (target.rotation * offset);

        // Move a câmera suavemente da posição atual para a desejada
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;

        // Faz a câmera olhar sempre para o jogador (ou seguir a rotação dele)
        // Lerp na rotação deixa o movimento de virar a esquina bem suavezinho
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, smoothSpeed * Time.deltaTime);
    }
}
