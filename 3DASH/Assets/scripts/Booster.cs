using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Booster : MonoBehaviour
{
    public float rotateSpeed;
    public float pulseSpeed;
    public float pulseAmount;

    private Vector3 startScale;


    void Start()
    {
        startScale = transform.localScale;
    }

  
    void Update()
    {
        // transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);

        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseSpeed;
        transform.localScale = startScale * pulse;


    }
}
