using UnityEngine;

public class Glass : MonoBehaviour
{   
    private bool fireTouching = false;
    private bool waterTouching = false;
    private float timer = 0f;
    public float breakTime = 1f;
    public AudioClip SFX;
    void Update()
    {
        if (fireTouching && waterTouching)
        {
            timer += Time.deltaTime;

            if (timer >= breakTime)
            {
                BreakGlass();
            }
        }
        else
        {
            timer = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fire"))
            fireTouching = true;
            

        if (other.CompareTag("Water"))
            waterTouching = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Fire"))
            fireTouching = false;

        if (other.CompareTag("Water"))
            waterTouching = false;
    }


    private void BreakGlass()
    {
        Destroy(gameObject);
        SoundManager.instance.PlaySound(SFX);
    }
}
