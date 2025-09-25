using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Count : MonoBehaviour
{
    public Text counter;
    int count_;
    

    // Start is called before the first frame update
    void Start()
    {
        count_ = 0;
        counter.text = count_.ToString();
    }
    public void AddPoint()
    {
        count_++;
        counter.text = count_.ToString();
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("SampleScene");
        Time.timeScale = 1.0f;
    }

}
