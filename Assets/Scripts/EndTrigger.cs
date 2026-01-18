
using System.Runtime.CompilerServices;
using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public gameManager gamemanager;
    public extendgnd extendGnd;



    void OnTriggerEnter()
    {
        GameObject ParentGO=transform.parent.gameObject;

        //gamemanager.CompleteLevel();
        //Debug.Log("triggered");
        extendGnd.extendgndfunc(gameObject); //You are inside EndTrigger.cs, so: gameObject == EndTrigger   gameObject: obj holding the script
        extendGnd.destriyGround(ParentGO);
        }
    // Start is called before the first frame update
    }
