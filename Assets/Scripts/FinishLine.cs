using UnityEngine;
using UnityEngine.SceneManagement; // Importante para recarregar a cena

public class FinishLine : MonoBehaviour
{
    [SerializeField] float reloadDelay = 2f; // Tempo de espera antes de reiniciar o jogo
    bool hasFinished = false; // Evita que o evento de vitória toque múltiplas vezes se o jogador continuar encostando

    private void OnCollisionEnter(Collision other)
    {
        // Se a entidade que colidiu tem a Tag "Player" e nós ainda não vencemos
        if (other.gameObject.tag == "Player" && !hasFinished)
        {
            hasFinished = true; // Marca como vencido para o código IF não rodar duas vezes seguidas
            Debug.Log("Você Venceu! Reiniciando a fase...");
            
            // Aqui você pode adicionar sons de vitória no futuro:
            // GetComponent<AudioSource>().Play();

            // Chama o método ReloadScene depois de `reloadDelay` segundos (ex: 2 segundos)
            Invoke("ReloadScene", reloadDelay);
        }
    }

    void ReloadScene()
    {
        // Pega o índice da cena (fase) atual e carrega ela de novo
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
}
