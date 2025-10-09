using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeybindManager : MonoBehaviour
{
    public TextMeshProUGUI jumpKeyText;
    public TextMeshProUGUI moveLeftKeyText;
    public TextMeshProUGUI moveRightKeyText;
    public TextMeshProUGUI climbUpKeyText;
    public TextMeshProUGUI climbDownKeyText;
    public TextMeshProUGUI darkenColourKeyText;
    public TextMeshProUGUI lightenColourKeyText;
    public TextMeshProUGUI restoreColourKeyText;
    public TextMeshProUGUI greyColourKeyText;

    public Button jumpKeyButton;
    public Button moveLeftKeyButton;
    public Button moveRightKeyButton;
    public Button climbUpKeyButton;
    public Button climbDownKeyButton;
    public Button darkenColourKeyButton;
    public Button lightenColourKeyButton;
    public Button restoreColourKeyButton;
    public Button greyColourKeyButton;
    public Button saveButton;

    private KeyCode jumpKey;
    private KeyCode moveLeftKey;
    private KeyCode moveRightKey;
    private KeyCode climbUpKey;
    private KeyCode climbDownKey;
    private KeyCode darkenColourKey;
    private KeyCode lightenColourKey;
    private KeyCode restoreColourKey;
    private KeyCode greyColourKey;

    private string keyToRebind = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Load saved keys or set defualts
        jumpKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("JumpKey", "Space"));
        moveLeftKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("MoveLeftKey", "A"));
        moveRightKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("MoveRightKey", "D"));
        climbUpKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ClimbUpKey", "W"));
        climbDownKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ClimbDownKey", "S"));
        darkenColourKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("DarkenColourKey", "Q"));
        lightenColourKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("LightenColourKey", "E"));
        restoreColourKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("RestoreColourKey", "R"));
        greyColourKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("GreyColourKey", "F"));

        UpdateUI();

        // Add listeners to buttons
        jumpKeyButton.onClick.AddListener(() => StartRebind("JumpKey"));
        moveLeftKeyButton.onClick.AddListener(() => StartRebind("MoveLeftKey"));
        moveRightKeyButton.onClick.AddListener(() => StartRebind("MoveRightKey"));
        climbUpKeyButton.onClick.AddListener(() => StartRebind("ClimbUpKey"));
        climbDownKeyButton.onClick.AddListener(() => StartRebind("ClimbDownKey"));
        darkenColourKeyButton.onClick.AddListener(() => StartRebind("DarkenColourKey"));
        lightenColourKeyButton.onClick.AddListener(() => StartRebind("LightenColourKey"));
        restoreColourKeyButton.onClick.AddListener(() => StartRebind("RestoreColourKey"));
        greyColourKeyButton.onClick.AddListener(() => StartRebind("GreyColourKey"));
        saveButton.onClick.AddListener(SaveKeys);

    }

    // Update is called once per frame
    void Update()
    {
        if (!string.IsNullOrEmpty(keyToRebind) && Input.anyKeyDown)
        {
            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    SetKey(keyToRebind, key);
                    keyToRebind = null;
                    break;
                }
            }
        }
    }

    void StartRebind(string keyName)
    {
        keyToRebind = keyName;
        Debug.Log("Press a key to rebind " + keyName);
    }

    void SetKey(string keyName, KeyCode newKey)
    {
        switch (keyName)
        {
            case "JumpKey":
                jumpKey = newKey;
                break;
            case "MoveLeftKey":
                moveLeftKey = newKey;
                break;
            case "MoveRightKey":
                moveRightKey = newKey;
                break;
            case "ClimbUpKey":
                climbUpKey = newKey;
                break;
            case "ClimbDownKey":
                climbDownKey = newKey;
                break;
            case "DarkenColourKey":
                darkenColourKey = newKey;
                break;
            case "LightenColourKey":
                lightenColourKey = newKey;
                break;
            case "RestoreColourKey":
                restoreColourKey = newKey;
                break;
            case "GreyColourKey":
                greyColourKey = newKey;
                break;
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        jumpKeyText.text = "Jump: " + jumpKey.ToString();
        moveLeftKeyText.text = "Left: " + moveLeftKey.ToString();
        moveRightKeyText.text = "Right: " + moveRightKey.ToString();
        climbUpKeyText.text = "Up: " + climbUpKey.ToString();
        climbDownKeyText.text = "Down: " + climbDownKey.ToString();
        darkenColourKeyText.text = "Darken: " + darkenColourKey.ToString();
        lightenColourKeyText.text = "Lighten: " + lightenColourKey.ToString();
        restoreColourKeyText.text = "Restore: " + restoreColourKey.ToString();
        greyColourKeyText.text = "Grey: " + greyColourKey.ToString();
    }

    void SaveKeys()
    {
        PlayerPrefs.SetString("JumpKey", jumpKey.ToString());
        PlayerPrefs.SetString("MoveLeftKey", moveLeftKey.ToString());
        PlayerPrefs.SetString("MoveRightKey", moveRightKey.ToString());
        PlayerPrefs.SetString("ClimbUpKey", climbUpKey.ToString());
        PlayerPrefs.SetString("ClimbDownKey", climbDownKey.ToString());
        PlayerPrefs.SetString("DarkenColourKey", darkenColourKey.ToString());
        PlayerPrefs.SetString("LightenColourKey", lightenColourKey.ToString());
        PlayerPrefs.SetString("RestoreColourKey", restoreColourKey.ToString());
        PlayerPrefs.SetString("GreyColourKey", greyColourKey.ToString());
        PlayerPrefs.Save();
        Debug.Log("Keys Saved!");
    }

    public KeyCode GetKey(string action)
    {
        switch (action)
        {
            case "JumpKey":
                return jumpKey;
            case "MoveLeftKey":
                return moveLeftKey;
            case "MoveRightKey":
                return moveRightKey;
            case "ClimbUpKey":
                return climbUpKey;
            case "ClimbDownKey":
                return climbDownKey;
            case "DarkenColourKey":
                return darkenColourKey;
            case "LightenColourKey":
                return lightenColourKey;
            case "RestoreColourKey":
                return restoreColourKey;
            case "GreyColourKey":
                return greyColourKey;
            default:
                return KeyCode.None;
        }
    }
}
