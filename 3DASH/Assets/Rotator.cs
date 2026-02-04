using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    public Renderer mySrite;
    public playercontroler playerControler;
    public float angle;

   
    void Start()
    {
        
    }

   
    void Update()
    {
        ManageRotation();
    }
    void ManageRotation()
    {
        if (!playerControler.isGrounded())
            RotatePlayer();
        else
            NotRotatePlayer();


    }

    void RotatePlayer()
    {
        mySrite.transform.localEulerAngles += Vector3.forward * Time.deltaTime * angle;
    }

void NotRotatePlayer()
    {

 }

}
