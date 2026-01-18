using UnityEngine;

public class playerMOvement : MonoBehaviour
{
    public Rigidbody rb;
    public float forwardForce=2000f;
    public float sidewayForce=500f;
    bool moveLeft;
    bool moveRight;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        moveLeft=Input.GetKey(KeyCode.A);
        moveRight=Input.GetKey(KeyCode.D);
        
    }
    // Update is called once per frame
    void FixedUpdate()
        {
        rb.AddForce(0,0,forwardForce*Time.deltaTime);
        if (moveRight)
        {
            rb.AddForce(sidewayForce*Time.deltaTime,0,0,ForceMode.VelocityChange);
        }
        if (moveLeft)
        {
            rb.AddForce(-sidewayForce*Time.deltaTime,0,0,ForceMode.VelocityChange);
        }
        if(rb.position.y < -3f)
        {
            //Debug.Log("wtf");
            FindObjectOfType<gameManager>().EndGame();   //gameManager script lai ref leko here

        }

        
    }
}