using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class World : MonoBehaviour
{
    public GameObject wall_;
    float cooldown_ = 1.5f;
    bool create = true;

    // Start is called before the first frame update
    void Start()
    {

        createWall(4);
        createWall(8);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position += new Vector3(-0.05f, 0, 0);

        if (create) { createWall(); }
        cooldown();
    }

    void cooldown()
    {
        if (cooldown_ >= 1.5f)
        {
            create = true;
            cooldown_ = 0;
        }
        else
        {
            cooldown_ += Time.deltaTime;
        }
    }

    void createWall(float position = 0)
    {
        float random = Random.Range(-3f, 3f);
        if (position == 0)
        {
            Instantiate(wall_, new Vector3(12f, random, 0), Quaternion.identity, transform);
            create = false;
        }
        else
        {
            Instantiate(wall_, new Vector3(position, random, 0), Quaternion.identity, transform);
            create = false;
        }
    }
}
