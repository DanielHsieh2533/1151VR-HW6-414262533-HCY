using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float dropSpeed = -0.03f;
    GameObject director;

    void Start()
    {
        this.director = GameObject.Find("GameDirector");
    }
    // Update is called once per frame
    void Update()
    {
        if(!this.director.GetComponent<GameDirector>().pause)
        {    
            transform.Translate(0, this.dropSpeed, 0);
            if(transform.position.y < -1.0f)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
