
using UnityEngine;

public class followPlayer : MonoBehaviour
{
    public  Transform player;
    public Vector3 offset;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        transform.position=player.position + offset;  //tranform:It automatically refers to the object this script is attached to. since this script is attacked to camera, so transform represents that of camera
    }
}
