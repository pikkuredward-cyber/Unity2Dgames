using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class playercontroler : MonoBehaviour
{
    private Rigidbody2D rig;
    public float moveSpeed;
    public float jumpSpeed;
    public bool isJumping = false;
    public Transform GroundDetector;
    public LayerMask GroundLayer;
    public float GroundRadius;
    public AudioSource music;
    public AudioClip jumpSound;
    public AudioClip coinSound;
    public int wallet;
    public Text walletText;
    public GameObject coineffect;
    public GameObject winText;
    public float baseSpeed;
    private Coroutine speedBoost;


        private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        walletText.text = "MY SCORE: " + wallet;
        winText.SetActive(false);
        baseSpeed = moveSpeed;
    }

   
    void Update()
    {
        if (Input.GetMouseButtonDown(0)  || Input.GetMouseButton(0) )
            Jump();

    }

    private void FixedUpdate()
    {
       
        Vector2 velocity = rig.velocity;
        velocity.x = moveSpeed;
        if(isJumping)
        {
            music.PlayOneShot(jumpSound);
            velocity.y = jumpSpeed;
            isJumping = false;
        }
       
        rig.velocity = velocity;
    }

    public void Jump()
    {   if(isGrounded())
        isJumping = true;
    }

    public bool isGrounded()
    {
        Collider2D ground = Physics2D.OverlapCircle(GroundDetector.position,GroundRadius,GroundLayer);
        return ground != null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
      if (collision.gameObject.tag == "coin")
   
      {
            Destroy(collision.gameObject);
            Instantiate(coineffect,collision.transform.position,Quaternion.identity);
            wallet = wallet + 1;
            walletText.text = "MY SCORE: " + wallet;
            music.PlayOneShot(coinSound);


      }

        else if (collision.gameObject.tag =="end")
        {
            //SceneManager.LoadScene(0);
            winText.SetActive(true);
        }
    }


 public void BoostSpeed(float newspeed, float duratiom)
   {

   }

}
