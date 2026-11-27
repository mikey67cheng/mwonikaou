using UnityEngine;
using TMPro;

public class ball : MonoBehaviour
{
    public TextMeshProUGUI countText; 

    private float startY = 8.75f;     
    private float groundY = 0.75f;   
    private float speed = 0f;         
    private float gravity = -15f;     
    private float bounceSpeed = 15.5f;
    private int count = 0;            

    void Start()
    {
        
        ResetBall();
    }

    void Update()
    {
        
        speed += gravity * Time.deltaTime;
        transform.Translate(0, speed * Time.deltaTime, 0);

        
        if (transform.position.y <= groundY)
        {
            transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
            speed = bounceSpeed; 

            
            count++;
            UpdateText();
        }

        
        if (Input.GetMouseButtonDown(0))
        {
            bounceSpeed += 3f;
            if (speed > 0) speed += 3f; 
        }

        
        if (Input.GetMouseButtonDown(1))
        {
            ResetBall();
        }
    }

    void ResetBall()
    {
        transform.position = new Vector3(transform.position.x, startY, transform.position.z);
        speed = 0f;
        bounceSpeed = 15.5f; 
        count = 0;
        UpdateText();
    }

    void UpdateText()
    {
        if (countText != null)
        {
            countText.text = "bounce: " + count;
        }
    }
}