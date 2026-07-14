using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour, IToggleable
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2.0f;

    [SerializeField] private bool isMoving = false;
    private Transform targetPoint;
    private Vector3 lastPosition;

    //hashset is a better datastructure to use here imo
    private HashSet<Rigidbody2D> playersOnPlatform = new HashSet<Rigidbody2D>();
    void Start()
    {
        targetPoint = pointB;
        lastPosition = transform.position;
    }

    void Update()
    {
        if (!isMoving)
        {
            return;
        }

        //need this as the framerate of PCs is not consistent.
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, Time.deltaTime * speed);

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.05f)
        {
            targetPoint = (targetPoint == pointA) ? pointB : pointA;
        }
    }

    /* This preceding code, is to ensure character player STAYS on the platform
     * and does not fall off (hopefully) or need to move/balance on the platform
     * might need to optimize later
    */
    public void LateUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        
        if (delta != Vector3.zero)
        {
            foreach (Rigidbody2D playerRb in playersOnPlatform)
            {
                // ADD delta directly to rigidbody position bypasses velocity so it doesnt fight player movement
                playerRb.position += new Vector2(delta.x, delta.y);
            }
        }

        lastPosition = transform.position;
    }

    //mvmt for player on the platform
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                playersOnPlatform.Add(rb);
            }
        }
    }

    //mvmt for player on the platform
    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                playersOnPlatform.Remove(rb);
            }
        }
    }
    public void OnTurnOn()
    {
        isMoving = true;
    }

    public void OnTurnOff()
    {
        isMoving = false;
    }
}
