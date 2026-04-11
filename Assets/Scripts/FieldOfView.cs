using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class FieldOfView : MonoBehaviour
{
    public float viewRadius;
    public float viewAngle;

    public Transform home;
    public GameObject lizardPrefab;

    public LayerMask sugarMask;
    public LayerMask homeMask;
    public LayerMask bluePheromoneMask;
    public LayerMask redPheromoneMask;
    [SerializeField] private LayerMask obstacleMask;
    public LayerMask lizardMask;

    [SerializeField] public Ant ant;
    [SerializeField] public LizardScript lizardScript;

    public bool seeHouse=false;
    public bool obstacleBool = false;
    private void Start()
    {
     
    }
    void Update()
    {
        FindVisibleTargets();
    }

    private void FindVisibleTargets()
    {
        Collider2D[] lizardsInView = Physics2D.OverlapCircleAll(transform.position, viewRadius, lizardMask);
        Debug.Log("lizards in view: " + lizardsInView.Length);
        Collider2D[] ObstaclesInView = Physics2D.OverlapCircleAll(transform.position, viewRadius, obstacleMask);

   
        Collider2D closestTargetLizard = null;
        float closestDistanceLizard = Mathf.Infinity;

        Collider2D[] bluesInView = Physics2D.OverlapCircleAll(transform.position, viewRadius, bluePheromoneMask);
        Collider2D closestTargetBlue = null;
        float closestDistanceBlue = Mathf.Infinity;

        if (lizardsInView.Length == 0)
        {
            if (!ant.gotSugar)
            {
                Collider2D[] sugarsInView = Physics2D.OverlapCircleAll(transform.position, viewRadius, sugarMask);
                //Debug.Log("sugars in view: " + sugarsInView.Length);
                Collider2D closestTargetSugar = null;
                float closestDistanceSugar = Mathf.Infinity;

                Collider2D[] redsInView = Physics2D.OverlapCircleAll(transform.position, viewRadius, redPheromoneMask);
                Collider2D closestTargetRed = null;
                float closestDistanceRed = 0.00001f;


                if (sugarsInView.Length != 0)
                {
                    for (int i = 0; i < sugarsInView.Length; i++)
                    {
                        Vector2 directionToTarget = (sugarsInView[i].transform.position - transform.position).normalized;
                        float angleToTarget = Vector2.Angle(transform.right, directionToTarget);

                        if (angleToTarget < viewAngle / 2)
                        {
                            float distanceSqrToTarget = (sugarsInView[i].transform.position - transform.position).sqrMagnitude;
                            if (distanceSqrToTarget < closestDistanceSugar)
                            {
                                closestDistanceSugar = distanceSqrToTarget;
                                closestTargetSugar = sugarsInView[i];
                                if (!Physics2D.Raycast(transform.position, directionToTarget, closestDistanceSugar, obstacleMask))
                                {
                                    ant.MoveTowards(sugarsInView[i].transform.position);
                                }

                            }

                        }
                    }
                }
                else if (sugarsInView.Length == 0)
                {
                    for (int i = 0; i < redsInView.Length; i++)
                    {
                        Vector2 directionToTarget = (redsInView[i].transform.position - transform.position).normalized;
                        float angleToTarget = Vector2.Angle(transform.right, directionToTarget);
                        if (angleToTarget < viewAngle / 2)
                        {
                            float distSqrToTarget = (redsInView[i].transform.position - transform.position).sqrMagnitude;
                            if (distSqrToTarget > closestDistanceRed)
                            {
                                closestDistanceRed = distSqrToTarget;
                                closestTargetRed = redsInView[i];
                                if (!Physics2D.Raycast(transform.position, directionToTarget, closestDistanceRed, obstacleMask))
                                {
                                    ant.MoveTowards(redsInView[i].transform.position);
                                }
                            }

                        }
                    }

                }
            }

            else if (ant.gotSugar)
            {
               
                Collider2D[] homeInView = Physics2D.OverlapCircleAll(transform.position, viewRadius, homeMask);
                Debug.Log("home" + homeInView.Length);

                if (homeInView.Length == 0)
                {
                    for (int i = 0; i < bluesInView.Length; i++)
                    {
                        Vector2 directionToTarget = (bluesInView[i].transform.position - transform.position).normalized;
                        float angleToTarget = Vector2.Angle(transform.right, directionToTarget);
                        if (angleToTarget < viewAngle / 2)
                        {
                            float distSqrToTarget = (bluesInView[i].transform.position - home.transform.position).sqrMagnitude;
                            if (distSqrToTarget < closestDistanceBlue)
                            {
                                closestDistanceBlue = distSqrToTarget;
                                closestTargetBlue = bluesInView[i];
                                if (!Physics2D.Raycast(transform.position, directionToTarget, closestDistanceBlue, obstacleMask))
                                {
                                    ant.MoveTowards(bluesInView[i].transform.position);
                                }
                            }

                        }
                    }
                }
                else if (homeInView.Length != 0)
                {
                    for (int i = 0; i < homeInView.Length; i++)
                    {
                        Vector2 directionToTarget = (homeInView[i].transform.position - transform.position).normalized;
                        float angleToTarget = Vector2.Angle(transform.right, directionToTarget);
                        if (angleToTarget < viewAngle / 2)
                        {
                            float distSqrToTarget = (homeInView[i].transform.position - transform.position).sqrMagnitude;
                            if (!Physics2D.Raycast(transform.position, directionToTarget, distSqrToTarget, obstacleMask))
                            {
                                ant.MoveTowards(homeInView[i].transform.position);
                            }

                        }
                    }
                }

            }


        }
        if (lizardsInView.Length != 0)
        {
            Debug.Log("Lizards in view: " + lizardsInView.Length);

            List<Vector2> lizardChildPositions = new List<Vector2>();

            foreach (Collider2D lizardCollider in lizardsInView)
            {

                LizardScript lizardScript = lizardCollider.GetComponent<LizardScript>();
              
               
                    Vector2[] positions = lizardScript.GetChildPositions();
                    lizardChildPositions.AddRange(positions);
                
            
            }


            foreach (Vector2 position in lizardChildPositions)
            {
                ant.MoveTowards(2 * (Vector2)transform.position - position);
            
            }
        }
    }

    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.z;
        }
        return new Vector3(Mathf.Cos(angleInDegrees * Mathf.Deg2Rad), Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0);
    }
}
