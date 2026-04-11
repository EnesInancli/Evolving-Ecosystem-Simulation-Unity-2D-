using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;


public class Ant : MonoBehaviour
{
    //[SerializeField] SpawnObject spawnObject;

    [SerializeField] GameObject bluePheromone;
    [SerializeField] GameObject redPheromone;
    [SerializeField] GameObject Home;

    [SerializeField] public float maxSpeed = 2;
    [SerializeField] public float steerStrength = 2;
    [SerializeField] public float wanderStrength = 0.7f;
    [SerializeField] public float maxWanderStrength = 4f;
    [SerializeField] public float wanderStrengthDecayRate = 0.015f;
    [SerializeField] public float lifeTime;
    [SerializeField] public float count=1;

    [SerializeField] public int desiredCount;

    public float distanceHome;

    public bool gotSugar = false;
    public bool atHome = false;
    public bool turnBool = false;
    public bool hitObstacle = false; 

    private Vector2 position;
    private Vector2 velocity;
    private Vector2 desiredDirection;

    public Rigidbody2D rigidbody2D;
    public SpriteRenderer spriteRenderer;
    public Transform currentTransform;

    public Sprite antWsugar;
    public Sprite antWorker;

    void Start()
    {
        position = FindObjectOfType<SpawnObject>().spawnPosition;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidbody2D = GetComponent<Rigidbody2D>();
        StartCoroutine(SpawnPheromone());
        

    }

    void FixedUpdate()
    {
        BasicsOfMovement();
        distanceHome = Vector2.Distance(transform.position, Home.transform.position);
    }
    public void BasicsOfMovement()
    {
        //------------------------Basics of Movement------------------------\\
        wanderStrength = Mathf.Clamp(wanderStrength - wanderStrengthDecayRate * Time.deltaTime, 0.4f, maxWanderStrength);

        desiredDirection = (desiredDirection + Random.insideUnitCircle * wanderStrength).normalized;

        Vector2 desiredVelocity = desiredDirection * maxSpeed;
        Vector2 desiredStreeingForce = (desiredDirection - velocity) * steerStrength;
        Vector2 accleration = Vector2.ClampMagnitude(desiredStreeingForce, steerStrength) / 1;

        velocity = Vector2.ClampMagnitude(velocity + accleration * Time.deltaTime, maxSpeed);
        position += velocity * Time.deltaTime * 10;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0, angle));
        //------------------------Basics of Movement------------------------\\
    }
    public void MoveTowards(Vector2 targetPosition)
    {
       // Debug.Log("Moving towards target at position: " + targetPosition);

        Vector2 direction = (targetPosition - position).normalized;
        velocity = direction * maxSpeed/2.5f;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Sugar" && !gotSugar)
        {
            Debug.Log("sugar");
            Vector3 currentEulerAngles = transform.rotation.eulerAngles;
            MoveTowards(new Vector2(-transform.position.x,-transform.position.y).normalized);
            Destroy(collision.gameObject);
            gotSugar = true;
            spriteRenderer.sprite = antWsugar;
            gameObject.tag = "AntWSugar";
        }
        else if (collision.gameObject.tag == "Home")
        {
            atHome = true;
            gotSugar = false;
            spriteRenderer.sprite = antWorker;
        }
       
      
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            MoveTowards(2*transform.position-collision.transform.position);
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Home")
        {
            atHome = false;
            gameObject.tag = "AntWorker";
        } 
    }
    IEnumerator SpawnPheromone()
    {
        yield return new WaitForSeconds(count);
        Vector2 currentAntPosition = transform.position;

        Quaternion rotationAdd = Quaternion.Euler(00, 0, 90);
        Quaternion newRotation = transform.rotation * rotationAdd;

        if (!gotSugar && distanceHome  > 42f)
        {
            StartCoroutine(FindObjectOfType<SpawnObject>().spawnNonLivingObject(0, bluePheromone, currentAntPosition, newRotation));
        }      
        else if(gotSugar && distanceHome > 42f)
        {
            StartCoroutine(FindObjectOfType<SpawnObject>().spawnNonLivingObject(0, redPheromone, currentAntPosition, newRotation));
        }

        StartCoroutine(SpawnPheromone());
    }
 }
