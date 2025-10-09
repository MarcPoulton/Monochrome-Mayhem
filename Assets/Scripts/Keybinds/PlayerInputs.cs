using UnityEngine;

public class PlayerInputs : MonoBehaviour
{
    // These values can be set in the Inspector or via a UI at runtime
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode moveLeftKey = KeyCode.A;
    public KeyCode moveRightKey = KeyCode.D;
    public KeyCode climbUpKey = KeyCode.W;
    public KeyCode climbDownKey = KeyCode.S;
    public KeyCode darkenColourKey = KeyCode.Q;
    public KeyCode lightenColourKey = KeyCode.E;
    public KeyCode restoreColourKey = KeyCode.R;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
