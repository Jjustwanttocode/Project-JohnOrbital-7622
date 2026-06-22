using UnityEngine;

public class BG_Parallax : MonoBehaviour
{
    public Transform cameraTransform;
    public float parallaxFactor = 0.5f;
    public float spriteWidth = 20f;

    private Vector3 lastCameraPosition;

    void Start()
    {
        lastCameraPosition = cameraTransform.position;
    }

    void Update() // for looping, aparantly update is for positioning things
    {//for now its hardcoded for 2 background pieces to keep things simple maybe can change for ms3
        float diff = transform.position.x - cameraTransform.position.x;

        if (diff < -spriteWidth) {// If too far left
            transform.position += Vector3.right * spriteWidth * 2f;
            Debug.Log("looping left");
        }
        else if (diff > spriteWidth) {// If too far right
            transform.position += Vector3.left * spriteWidth * 2f;
            Debug.Log("looping right");
        }
    }

    void LateUpdate() { // for BG movement, lateupdate is for things that move after everything is in place
        Vector3 delta = cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3(delta.x * parallaxFactor, 0, 0);

        lastCameraPosition = cameraTransform.position;
        Debug.Log("moving:" + delta.x * parallaxFactor);
    }
}
