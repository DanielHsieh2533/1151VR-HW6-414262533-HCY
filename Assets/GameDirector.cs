using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    GameObject timerText;
    GameObject pointText;
    GameObject levelText;
    float time = 30.0f;
    int point = 0;
    int level = 1;
    GameObject generator;

    public bool pause = false;

    public void GetApple()
    {
        this.point += 100;
    }

    public void GetBomb()
    {
        this.point /= 2;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.timerText = GameObject.Find("Time");
        this.pointText = GameObject.Find("Point");
        this.levelText = GameObject.Find("Level");
        this.generator = GameObject.Find("ItemGenerator");
    }

    // Update is called once per frame
    void Update()
    {
        this.time -= Time.deltaTime;
        this.timerText.GetComponent<TextMeshProUGUI>().text = this.time.ToString("F1");
        this.pointText.GetComponent<TextMeshProUGUI>().text = this.point.ToString() + " point";
        this.levelText.GetComponent<TextMeshProUGUI>().text = "level " + this.level.ToString();

        if(this.time < 0 && level <= 3)
        {
            this.time = 0;
            this.generator.GetComponent<ItemGenerator>().SetParameter(10000.0f, 0, 0);
            if(level < 3)
            {
                this.levelText.GetComponent<TextMeshProUGUI>().text = "left-click to next level";

            }
            else
            {
                this.levelText.GetComponent<TextMeshProUGUI>().text = "end";
            }
            pause = true;
        }

        if(this.time == 0 && Input.GetMouseButtonDown(0) && level < 3)
        {
            level++;
            pause = false;

            this.time = 30.0f;
            this.point = 0;
            float span = 1.0f;
            float speed = -0.03f - level * 0.01f;
            int ratio = 2 + (level - 1);
            this.generator.GetComponent<ItemGenerator>().SetParameter(span, speed, ratio);
        }
        else if(this.time == 0 && Input.GetMouseButtonDown(0) && level == 3)
        {
            level = 1;
            pause = false;

            this.time = 30.0f;
            this.point = 0;
            float span = 1.0f;
            float speed = -0.03f - level * 0.01f;
            int ratio = 2 + (level - 1);
            this.generator.GetComponent<ItemGenerator>().SetParameter(span, speed, ratio);
        }
    }
}
