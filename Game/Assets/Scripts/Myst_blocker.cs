using UnityEngine;

public class Myst_blocker : MonoBehaviour //because Amber should move boulders and not Myst. Can be made more general in future
{
    public Transform boulder;
    
    void Update()//this just sets the blocker's position as the associated object's position
    {
        if (boulder != null)
        {
            transform.position = boulder.position;
            transform.rotation = boulder.rotation;
        }
    }
}
