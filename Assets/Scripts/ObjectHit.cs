using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        // Mudamos a cor SOMENTE se bater no jogador e se este objeto ainda não foi atingido
        if (other.gameObject.tag == "Player" && gameObject.tag != "Hit")
        {
            // Se for obstáculo, pinte de preto. Caso contrário, nós assumimos que é parede, pintamos de vermelho.
            if (gameObject.name.Contains("Obstacle"))
            {
                GetComponent<MeshRenderer>().material.color = Color.black;
                Debug.Log("Você bateu num obstáculo!");
            }
            else
            {
                GetComponent<MeshRenderer>().material.color = Color.red;
                Debug.Log("Você bateu numa parede!");
            }

            // Útil marcá-lo para sabermos que já o atingimos (opcional, mas boa prática)
            gameObject.tag = "Hit";
        }
    }
}
