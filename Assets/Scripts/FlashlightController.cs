using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class FlashlightController : MonoBehaviour
{
    public GameObject flashlight;
    public FlashlightBattery battery;
    private TextMeshProUGUI batteryText;

    //Checks to see if the Player has the flashlight, auto set to false because they dont start with it. 
    private bool hasFlashlight = false;

    private void Start()
    {
        flashlight.SetActive(false);

        // Automatically finds BatteryText in the Canvas when the Player spawns
        GameObject textObj = GameObject.Find("BatteryText");
        if (textObj != null)
        {
            batteryText = textObj.GetComponent<TextMeshProUGUI>();
            batteryText.text = ""; //has battery displayed as an empty string so it does not appear on main menu screen.
        }
    }
    //When the flashlight is picked up this runs.
    public void PickUpFlashlight()
    {
        hasFlashlight = true;
        flashlight.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) //If e key is pressed run the stuff below.
        {
            if (hasFlashlight) //if player has the flashlight run the stuff below.
            {
                if (flashlight.activeSelf) //If flashlight is currently turned on run stuff below.
                {
                    flashlight.SetActive(false);
                }
                else if (battery == null || battery.HasBattery())
                {
                    flashlight.SetActive(true);
                }
            }
        }

        if (hasFlashlight && battery != null && batteryText != null)
        {
            batteryText.text = "Battery: " + battery.GetBatteryPercent() + "%"; //displays battery percentage.
        }
    }
}