using UnityEngine;

public class TriggerProjetile : MonoBehaviour
{
    // Agora usamos um Array (Lista) de GameObjects. Assim você pode colocar
    // 1 projétil ou 50 projéteis no Inspector sem mexer no código!
    [SerializeField] GameObject[] projetiles;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            // O código passa por cada projétil da sua lista e o ativa
            foreach (GameObject proj in projetiles)
            {
                if (proj != null)
                {
                    proj.SetActive(true);
                }
            }

            // Destrói o trigger para que não seja acionado novamente
            Destroy(gameObject);
        }
    }
}
