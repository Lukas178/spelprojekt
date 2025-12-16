using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private GameObject[] waypoints;
    
    private int i = 0;
    private float speed = 2f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, waypoints[i].transform.position) < 0.1f)
        {
            if (i < waypoints.Length - 1)
            {
                i++;
            }
            else
            {
                i = 0;
            }


        }

        transform.position = Vector2.MoveTowards(transform.position, waypoints[i].transform.position, speed * Time.deltaTime);

    }
}
