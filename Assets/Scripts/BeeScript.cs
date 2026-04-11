using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeeScript : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float range;
    [SerializeField] float maxDistance;

    Vector2 Distance;

    bool waiting = false;
    float currentTimeBee = 0;
    float maxTimeBee=2f;
    bool isPollinating = false;

    BeeFieldOfView fov;

    void Start()
    {
        fov = GetComponent<BeeFieldOfView>();  //BeeFieldOfView Scriptimizi bu scriptte kattık
        SetNewDestination();
    }

    void Update()
    {
        if (!isPollinating)
        {
            if (Vector2.Distance(transform.position, Distance) > range)
            {
                transform.position = Vector2.MoveTowards(transform.position, Distance, speed * Time.deltaTime);
            }

            Vector2 direction = Distance - (Vector2)transform.position;
            if (direction != Vector2.zero)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
            }

            if (Vector2.Distance(transform.position, Distance) < range)
            {
              
                    SetNewDestination();
            }
        }
    }

   void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("denemee");
    if (other.gameObject.tag=="Flower" && !isPollinating && other.gameObject.layer != LayerMask.NameToLayer("PollinatedFlower"))
    {
        Debug.Log("denemee2");
        isPollinating = true;
       StartCoroutine(PollinateFlower(other));
    }
}

IEnumerator PollinateFlower(Collider2D flower)
{
    float oldSpeed = speed;
    currentTimeBee = 0;
    speed = 0;

    Debug.Log("Starting pollination");
    while (currentTimeBee < maxTimeBee)
    {
        currentTimeBee += Time.deltaTime;
        yield return null;
    }

    Debug.Log("Pollination complete, changing flower layer");
    flower.gameObject.layer = LayerMask.NameToLayer("PollinatedFlower");
    Debug.Log("Flower Layer Changed to: " + LayerMask.LayerToName(flower.gameObject.layer));
    speed = oldSpeed;
    isPollinating = false;
    SetNewDestination();
}



    public void SetDestination(Vector2 newDestination)
    {
        Distance = newDestination;
        waiting = true;
    }

    void SetNewDestination()
    {
        
            float currentPositionx = transform.position.x;
            float currentPositiony = transform.position.y;
            Distance = new Vector2(currentPositionx + Random.Range(-maxDistance, maxDistance), currentPositiony + Random.Range(-maxDistance, maxDistance));


    }
}
