using UnityEngine;

public class Cookie : ResetableBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player") || !GetComponent<Cookie>().enabled) return;
        
        if (gameObject.CompareTag("SuperCookie")) GameEvents.SuperCookieEaten();
        else GameEvents.CookieEaten();

        Destroy(gameObject);
        if(AllCookiesEaten(transform.parent)) GameEvents.GameWon();
    }
    bool AllCookiesEaten(Transform cookieParent)
    {
        return cookieParent.childCount == 1;
    }
    public override void Reset()
    {
        Destroy(gameObject);
    }
}
