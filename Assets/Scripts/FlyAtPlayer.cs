using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    Vector3 playerPosition;
    [SerializeField] float speed = 1.0f;
    // Start é chamado uma vez antes da primeira execução do Update após o MonoBehaviour ser criado
    void Start()
    {
        // Se o player não foi associado no Inspector, tenta achar pela Tag
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                Debug.LogWarning("Jogador não encontrado! Nenhuma Tag 'Player' na cena.");
                return;
            }
        }

        DestroyWhenReached();

        playerPosition = player.transform.position;
    }

    // Update é chamado uma vez por frame
    void Update()
    {
        if (player == null) return;

        MoveToPlayer();
        DestroyWhenReached();
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, speed * Time.deltaTime);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject);
        }
    }
}
