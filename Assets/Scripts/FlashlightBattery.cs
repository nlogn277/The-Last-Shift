using UnityEngine;

public class FlashlightBattery : MonoBehaviour
{
    public float maxBattery = 100f;
    public float currentBattery = 50f;
    public float drainPerSecond = 5f;

    private void Start()
    {
        currentBattery = maxBattery;
    }

    private void Update()
    {
        currentBattery -= drainPerSecond * Time.deltaTime;

        if (currentBattery <= 0f)
        {
            currentBattery = 0f;
            gameObject.SetActive(false);
        }
    }
    //checks to make sure battery is above 0.
    public bool HasBattery()
    {
        return currentBattery > 0f;
    }

    //Method responsbile for recharging the flashlight.
    public void Recharge(float amount)
    {
        currentBattery += amount;
        if (currentBattery > maxBattery)
        {
            currentBattery = maxBattery;
        }
    }
    //Getter for current battery Percent.
    public int GetBatteryPercent()
    {
        return (int)currentBattery;
    }
}