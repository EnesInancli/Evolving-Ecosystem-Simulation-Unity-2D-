using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    private Camera mainCam;
    [SerializeField] public float scrollSpeed = 10f;
    [SerializeField] public float minZoom = 3f;
    [SerializeField] public float maxZoom = 600f;

    [HideInInspector] public float moveAmount;

    public Vector3 firstMousePosition;
    public Vector3 secondMousePosition;

    void Start()
    {
       mainCam = GetComponent<Camera>();
    }
    void Update()
    {
       

        float  scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0)
        {
            moveAmount = scrollInput * scrollSpeed;
            mainCam.orthographicSize -= moveAmount;
            mainCam.orthographicSize = Mathf.Clamp(mainCam.orthographicSize, minZoom, maxZoom);
        }

        if(Input.GetMouseButtonDown(0))
        {
            firstMousePosition = mainCam.ScreenToWorldPoint(Input.mousePosition);
        }

        if( Input.GetMouseButton(0))
        {
            secondMousePosition = mainCam.ScreenToWorldPoint(Input.mousePosition);
            transform.position += firstMousePosition - secondMousePosition;
        }
        


    }
}
