using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEntity : MonoBehaviour
{
    public float move_speed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        jump();
    }

    void jump()
    {
        if (Input.GetKeyDown(KeyCode.Space)) { gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.up * move_speed); }
    }
}
