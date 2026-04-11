using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeTime : MonoBehaviour
{
    public float spentLifeTime;
    [SerializeField] public float maxLifeTime;
    void Start()
    {
        
    }


    void Update()
    {
        spentLifeTime += Time.deltaTime;
        if ( spentLifeTime > maxLifeTime)
        {
            Destroy(gameObject);
        }
    }
}
