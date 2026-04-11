using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LizardOfView))]
public class LizardOfViewEditor : Editor
{
    private void OnSceneGUI()
    {
        LizardOfView lizardView = (LizardOfView)target;
        Handles.color = Color.green;
        Handles.DrawWireArc(lizardView.transform.position, Vector3.forward, Vector3.right, 360, lizardView.viewRadiusL);

        Vector3 viewAngleA = lizardView.DirFromAngle(-lizardView.viewAngleL / 2, false);
        Vector3 viewAngleB = lizardView.DirFromAngle(lizardView.viewAngleL / 2, false);

        Handles.DrawLine(lizardView.transform.position, lizardView.transform.position + viewAngleA * lizardView.viewRadiusL);
        Handles.DrawLine(lizardView.transform.position, lizardView.transform.position + viewAngleB * lizardView.viewRadiusL);
    }
}
