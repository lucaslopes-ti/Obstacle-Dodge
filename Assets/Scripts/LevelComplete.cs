using UnityEngine;

public class LevelComplete : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            // Opcional: Você pode carregar a próxima cena aqui usando SceneManager!
            Debug.Log("Parabéns! Você chegou no final do percurso e VENCEU O JOGO!");
            
            // Para efeitos de teste, podemos desativar o jogador ou destruir o cubo final
            // other.gameObject.SetActive(false); // Esconde o jogador
        }
    }
}
