using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Device;

public class StartCanvas : MonoBehaviour
{
    GameObject screen;
    // Start is called before the first frame update
    void Start() { 
        screen = GameObject.FindGameObjectWithTag("GameOverScreen");
        screen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0f)
        {
            screen.SetActive(true);
        }
    }
}
