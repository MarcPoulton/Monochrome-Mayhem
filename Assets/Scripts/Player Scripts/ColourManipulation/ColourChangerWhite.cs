using System.Xml.Serialization;
using UnityEngine;

public class ColourChangerWhite : MonoBehaviour
{
    [System.Obsolete]
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Change the allowed colour to white
            ColourAllowedManager.Instance.AllowedColourWhite();
            var changer = Object.FindAnyObjectByType<UIImageColourChanger>(FindObjectsInactive.Exclude);
            if (changer != null)
            {
                changer.ChangeToWhite();
            }
        }
    }
}
