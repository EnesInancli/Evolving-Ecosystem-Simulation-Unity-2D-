using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class LizardScript : MonoBehaviour
{
    [SerializeField] public float maxSpeedLizard = 2;
    [SerializeField] public float steerStrengthLizard = 2;
    [SerializeField] public float wanderStrengthLizard = 0.7f;
    [SerializeField] public float maxWanderStrengthLizard = 4f;
    [SerializeField] public float wanderStrengthDecayRateLizard = 0.015f;

    [SerializeField] private Vector2 position;
    private Vector2 velocity;
    private Vector2 desiredDirection;

    Transform transform;
    void Start()
    {

    }

    void Update()
    {

        transform = GetComponent<Transform>();
        BasicsOfMovement();

    }
    public void BasicsOfMovement()
    {
        //------------------------Basics of Movement------------------------\\
        wanderStrengthLizard = Mathf.Clamp(wanderStrengthLizard - wanderStrengthDecayRateLizard * Time.deltaTime, 0.1f, maxWanderStrengthLizard);

        desiredDirection = (desiredDirection + Random.insideUnitCircle * wanderStrengthLizard).normalized;

        Vector2 desiredVelocity = desiredDirection * maxSpeedLizard;
        Vector2 desiredStreeingForce = (desiredDirection - velocity) * steerStrengthLizard;
        Vector2 accleration = Vector2.ClampMagnitude(desiredStreeingForce, steerStrengthLizard) / 1;

        velocity = Vector2.ClampMagnitude(velocity + accleration * Time.deltaTime, maxSpeedLizard);
        position += velocity * Time.deltaTime * 10;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0, angle));
        //------------------------Basics of Movement------------------------\\
    }
    public void MoveTowardsLizard(Vector2 targetPosition)
    {
        // Debug.Log("Moving towards target at position: " + targetPosition);

        Vector2 direction = (targetPosition - position).normalized;
        velocity = direction * maxSpeedLizard / 2.5f;
    }
    public Vector2[] GetChildPositions()
    {
        Vector2[] childPositions = new Vector2[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            childPositions[i] = transform.GetChild(i).position;
        }
        return childPositions;
    }
}
