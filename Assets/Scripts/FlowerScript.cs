using UnityEngine;

public class FlowerScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Arı çiçeğe girdiğinde burası çalışacak
        if (other.CompareTag("Bee"))
        {
            Debug.Log("Bee entered the flower!");
            // Burada başka işlemler yapabilirsiniz
        }
    }
}