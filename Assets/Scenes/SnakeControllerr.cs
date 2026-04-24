using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class SnakeControllerr : MonoBehaviour
{

    public float movespeed;
    public float steerspeed;
    public int Gap;
    public int Score;
    public Text scoreText;

    public GameObject bodyPrefab;

    List<GameObject> bodyParts = new List<GameObject>();
    List<Vector3> positionHistory = new List<Vector3>();



    void Update()
    {
        transform.position += transform.forward * movespeed * Time.deltaTime;
        float steerDirection = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * steerDirection * steerspeed * Time.deltaTime);
        positionHistory.Insert(0, transform.position);

        int index = 0;
        foreach (var body in bodyParts)
        {
            Vector3 point = positionHistory[Mathf.Clamp(index * Gap, 0, positionHistory.Count - 1)];
            Vector3 moveDirection = point - body.transform.position;
            body.transform.position += moveDirection * movespeed * Time.deltaTime;
            body.transform.LookAt(point);
            index++;
        }

        scoreText.text = Score.ToString();


    }
    void GrowSnake()
    {
        GameObject body = Instantiate(bodyPrefab);
        bodyParts.Add(body);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag=="food")
        {
            GrowSnake();
            Destroy(other.gameObject);
            Score++;
        }
    }
}
