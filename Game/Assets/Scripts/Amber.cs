using UnityEngine;

public class Amber : PlayerBase
{
    [Header("Interact")]
    public float interactRange = 1f;
    public Myst myst;
    [SerializeField] public KeyCode temp;
    private bool steam = false;

    protected override void OnInteractPressed()
    {
        base.OnInteractPressed();

        //need to check again, because idw to change OnInteract to a boolean for defensive coding
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.5f, LayerMask.GetMask("Interactable"));
        if (hit != null) return;

        if (myst != null)
        {
            float dist = Vector2.Distance(transform.position, myst.transform.position);
            Debug.Log("Interact pressed");
            if (dist <= interactRange)
            {
                myst.ActivateSteam();
                return;
            }
        }
    }
    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(temp))
        {
            steam = !steam;
            anim.SetBool("steam", steam);
        }
    }
}
