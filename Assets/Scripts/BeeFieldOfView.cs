using System.Collections;
using UnityEngine;

public class BeeFieldOfView : MonoBehaviour
{
    public float viewRadius;
    [Range(1, 360)] public float viewAngle;

    public LayerMask targetLayer;
    public LayerMask obstructionLayer;

    private BeeScript beeScript;

    public bool CanSeeFlower { get; private set; }

    void Start()
    {
        beeScript = GetComponent<BeeScript>();
        StartCoroutine(FOVCheck());
    }

    private IEnumerator FOVCheck()
    {
        WaitForSeconds wait = new WaitForSeconds(0.01f);
        while (true)
        {
            yield return wait;
            FOV();
        }
    }

    private void FOV()
    {
        Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position, viewRadius, targetLayer);
        if (rangeCheck.Length > 0)
        {
            Transform target = rangeCheck[0].transform;
            Vector2 directionToTarget = (target.position - transform.position).normalized;

            if (Vector2.Angle(transform.right, directionToTarget) < viewAngle / 2)
            {
                float distanceToTarget = Vector2.Distance(transform.position, target.position);
                if (!Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionLayer))
                {
                    CanSeeFlower = true;
                    beeScript.SetDestination(target.position);
                }
                else
                {
                    CanSeeFlower = false;
                }
            }
            else
            {
                CanSeeFlower = false;
            }
        }
        else
        {
            CanSeeFlower = false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, viewRadius);

        Vector3 angle01 = DirectionFromAngle(transform.eulerAngles.z, -viewAngle / 2);
        Vector3 angle02 = DirectionFromAngle(transform.eulerAngles.z, viewAngle / 2);

        Gizmos.color = Color.black;
        Gizmos.DrawLine(transform.position, transform.position + angle01 * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + angle02 * viewRadius);

        if (CanSeeFlower)
        {
            Gizmos.color = Color.green;
        }
    }

    private Vector2 DirectionFromAngle(float eulerY, float angleInDegrees)
    {
        angleInDegrees += eulerY;
        return new Vector2(Mathf.Cos(angleInDegrees * Mathf.Deg2Rad), Mathf.Sin(angleInDegrees * Mathf.Deg2Rad));
    }
}
