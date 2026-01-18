
using UnityEngine;

public class playerCollision : MonoBehaviour
{
    public playerMOvement movement; 
    // Start is called before the first frame update
   void OnCollisionEnter (Collision collisionInfo)
    {
        if (collisionInfo.collider.tag=="obstacle")
        {
            //Debug.Log("obstacle detected");
            movement.enabled=false;
            FindObjectOfType<gameManager>().EndGame();   //gameManager script lai ref leko here
            gameEvent.TriggerPlayerAccident();
            
            
            
        }
    }
}
