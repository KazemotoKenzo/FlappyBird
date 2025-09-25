using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Success : MonoBehaviour
{
    Count count;

    // Start is called before the first frame update
    void Start()
    {
        count = GameObject.FindGameObjectWithTag("Counter").GetComponent<Count>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            count.AddPoint();
        }
    }
}
