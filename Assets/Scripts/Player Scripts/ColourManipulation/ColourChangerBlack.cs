using UnityEngine;

public class ColourChangerBlack : MonoBehaviour
{
    [System.Obsolete]
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Change the allowed colour to black
            ColourAllowedManager.Instance.AllowedColourBlack();
            var changer = Object.FindAnyObjectByType<UIImageColourChanger>(FindObjectsInactive.Exclude);
            if (changer != null)
            {
                changer.ChangeToBlack();
            }
        }
    }
}
