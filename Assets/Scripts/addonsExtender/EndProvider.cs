using UnityEngine;

public class EndProvider : MonoBehaviour
{
    public EndTrigger endTrigger;
    public EndTrigger GetEndTrigger()  // func wjth return type EndTrigger cause this has to return Script na
    {
        return endTrigger;
    }
  
}
