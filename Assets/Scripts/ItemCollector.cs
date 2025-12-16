using TMPro;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{


    [SerializeField] private TextMeshProUGUI text;
    private int points = 0;

    void OnTriggerEnter2D(Collider2D Collision)
    {
        if (Collision.gameObject.tag == "Fruit")
        {
            Destroy(Collision.gameObject);
            points++;
            text.text = "Points " + points;
        }
    }
}
