using UnityEngine;

public class RechargeStation : MonoBehaviour
{
    public float rechargePerSecond = 25f;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;

        // "true" allows finding FlashlightBattery even when Player Flashlight is switched off
        FlashlightBattery battery = other.GetComponentInChildren<FlashlightBattery>(true); //Had to find component because it will not safe otherwise.

        if (battery != null) //If battery field is assigned, run this if statement.
        {
            battery.Recharge(rechargePerSecond * Time.deltaTime);
        }
    }
}