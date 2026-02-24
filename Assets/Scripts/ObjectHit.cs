using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        // Don't change color if we hit the player itself or things we shouldn't care about
        if (other.gameObject.tag != "Player" && other.gameObject.tag != "Hit")
        {
            // Get the MeshRenderer component to change the material color
            GetComponent<MeshRenderer>().material.color = Color.red;
            
            // Helpful to tag it so we know we already hit it (optional but good practice)
            gameObject.tag = "Hit";
        }
    }
}
