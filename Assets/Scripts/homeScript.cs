using UnityEngine;
using UnityEngine.UI;

public class homeScript : MonoBehaviour
{
    public int sugarCount=0;

    public Text numberOfSugars;
    private void Update()
    {
        numberOfSugars.text = sugarCount.ToString();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "AntWSugar")
        {
            sugarCount++;
        }
    }
}
