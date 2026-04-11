using Unity.VisualScripting;
using UnityEngine;

public class LizardOfView : MonoBehaviour
{
    public float viewRadiusL;
    public float viewAngleL;

    [SerializeField] private LayerMask antWorker;
    [SerializeField] private LayerMask obstacleMask;

    [SerializeField] public LizardScript lizard;

    void Start()
    {

    }


    void Update()
    {
        FindVisibleTargetsLizard();
    }

    private void FindVisibleTargetsLizard()
    {
        Collider2D[] antsInView = Physics2D.OverlapCircleAll(transform.position, viewRadiusL,antWorker);
        Debug.Log("ants in view:"+antsInView.Length);
        Collider2D closestAnt = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < antsInView.Length; i++)
        {
            Vector2 directionToAnt = (antsInView[i].transform.position - transform.position).normalized;
            float angleToAnt = Vector2.Angle(transform.right, directionToAnt);  

            if(angleToAnt < viewAngleL / 2)
            {
                float distanceToAnt = (antsInView[i].transform.position-transform.position).sqrMagnitude;
                if(distanceToAnt < closestDistance)
                {
                    closestDistance = distanceToAnt;
                    closestAnt = antsInView[i];                 
                    if (!Physics2D.Raycast(transform.position, directionToAnt, closestDistance, obstacleMask))
                    {
                        lizard.MoveTowardsLizard(antsInView[i].transform.position);
                    }
                }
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
