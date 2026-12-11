using UnityEngine;

// Shows the door's locked/ending messages and opens the door when the case is solved
public class StorageDoor : MonoBehaviour
{
    // Message shows after all clues have been collected
    [TextArea(3,5)]
    [SerializeField] private string endingText = "Case solved! The storage door shut behind Eli and his card snapped. He's safe, and very Hungry";

    // Message shows if the clues are still missing
    [TextArea(3,5)]
    [SerializeField] private string lockedText = "The door is locked. Find all 5 clues first.";

    // The door's Animator that plays the opening
    [SerializeField] private Animator doorAnimator;

    // Only respond when the player enters trigger
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Show the ending if the case is solved
            if (CaseManager.Instance.IsCaseSolved())
            {
                // The case is solved, so open the door
                doorAnimator.SetTrigger("Open");

                ClueDisplayManager.Instance.ShowClue(endingText);
            }
            else
            {
                // Otherwise explain that the door is still locked
                ClueDisplayManager.Instance.ShowClue(lockedText);
            }
        }
    }
}