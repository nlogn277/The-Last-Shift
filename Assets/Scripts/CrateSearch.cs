using UnityEngine;
using UnityEngine.InputSystem;

public class CrateSearch : MonoBehaviour
{
    // Lists all searchabel crates
      [SerializeField] private Transform[] crates;
    // The crate that contains the keyvarrd
      [SerializeField] private Transform keyCardCrate;
      // The hidden keycard inside the special crate
       [SerializeField] private GameObject keyCard;
    // Maximum distance from which the player can search a crate
       [SerializeField] private float reachDistance = 3f;
    // Maximum angle from which the crate lid(hinge)can rotate X
     [SerializeField] private float openAngle = 100f;
    //Controls how quickly the lid can open
     [SerializeField] private float openSpeed = 2f;
    // Remembers which crates have already beeen opened.
     private bool[] opened;
    //It remebers th lid that is currently being animated
    private Transform openingLid;
    //Tracsk thre current lid aniamtionf rom 0 to 1
    private float openProgress = 0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Create one true/false slot for every crate
        opened = new bool[crates.Length];
    }

    // Update is called once per frame
    void Update()
    {
        //Animate a lid if one is currently opening
        if (openingLid != null)
        {
            // Move the animation progress toward 1
             openProgress += Time.deltaTime * openSpeed;
             //Blend the lid rotationf from clsoed to open.
             float currentAngle = Mathf.Lerp(0f, openAngle, openProgress);

            // Apply the rotation around the lid hinge's X axis
                openingLid.localEulerAngles = new Vector3(currentAngle, 0f, 0f);
                // Stop teacking the lid when the animation finsishes
                if (openProgress >= 1f)
                {
                    openingLid = null;
                }
        }

        // Stop if  no moouse is available
        if (Mouse.current == null)
        {
            return;
        }

        //Only search when the right mouse button is clicked in this case that is not the rigtmouse click
        if (!Mouse.current.rightButton.wasPressedThisFrame)
        {
            return;
        }

        // Find the player that was created when the game started
          GameObject player = GameObject.FindWithTag("Player");

        // Stop if there is no player or if the player does not exist yet.
        if (player == null)
        {
            return;
        }

        // -1 means no unopened crate has beeen found yet
          int closest = -1;

        // Start with the maximum distance the player can reach
        float closestDistance = reachDistance;

        //Check every crate in the array
        for (int i = 0; i< crates.Length; i++)

        {
            // Skip this crate if it has already been opened
              if (opened[i])
            {
                continue;
            }

            // Measure the distance between the player and this crate
             float distance = Vector3.Distance(
                player.transform.position,
                crates[i].position
            );

        // Remember this crate if it is the closest one in reach
        if (distance < closestDistance)
        {
            closestDistance = distance;
            closest = i;
        }

   // Stop if no unopened crate was within reach
        if (closest == -1)
        {
            Debug.Log("No unopened crate is close enough.");
            return;
        }

        // Remember that this crate has now been opened
        opened[closest] = true;

        // Find this crate's LidHinge child
        openingLid = crates[closest].Find("LidHinge");

        // Stop safely if the LidHinge could not be found
        if (openingLid == null)
        {
            Debug.LogError(
                "Could not find LidHinge inside " + crates[closest].name
            );
            return;
        }

        // Begin this lid's opening animation at the closed position
        openProgress = 0f;

        // Check whether the opened crate is the key card crate
        if (crates[closest] == keyCardCrate)
        {
            // Make the hidden key card visible
            keyCard.SetActive(true);

            // Move the key card above the crate
            keyCard.transform.localPosition = new Vector3(0f, 1f, 0f);
        }
        else
        {
            // Tell the player that the opened crate was empty
            ClueDisplayManager.Instance.ShowClue("Nothing here.");

        }
    }
}

}