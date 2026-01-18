

using UnityEngine;

public class extendgnd : MonoBehaviour
{
    public GameObject[] cubes;
    public float cooldownTime=1f;
    private float lastExtendTime= -Mathf.Infinity;
    public Transform instantiatePosition;


    public void extendgndfunc(GameObject goo) //goo==gameObject here which is endtriiger as it is paased in this func.
    {
        if(Time.time < lastExtendTime + cooldownTime)
        {
            return;
        }
        lastExtendTime=Time.time;

        //Debug.Log("instanstiate");
        int randomIndex=Random.Range(0,cubes.Length);
        var go=Instantiate(cubes[randomIndex]);
        Debug.Log(go);
        go.transform.position=goo.transform.position;
        EndTrigger endTrigger=go.GetComponent<EndProvider>().GetEndTrigger();  //endTrigger is just a variable here
        
        if (endTrigger != null)
        {
            endTrigger.extendGnd = this; // assign reference
        }

        

    }

    public void destriyGround(GameObject ParentHo)
    {
        Destroy(ParentHo,2f);
        
    }
    // Start is called before the first frame update
    

    // Update is called once per frame
    
}
