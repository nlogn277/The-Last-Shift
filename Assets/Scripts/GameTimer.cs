using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeLeft = 300f;
    public TextMeshProUGUI timerText;
    public GameObject missionFailedPanel;
    private bool isRunning = false;


    //Start the timer.
    public void StartTimer()
    {
        isRunning = true;
        timerText.gameObject.SetActive(true);
        if (missionFailedPanel != null)
        {
            missionFailedPanel.SetActive(false);
        }
    }
    //Will be called from CaseManager so when the player finds all clues the mission doesnt fail.
    public void StopTimer()
    {
        isRunning = false;
    }

    // Update is called once per frame
    private void Update()
    {
        //if isRunning returns false, stop the rest of update.
        if (!isRunning)
            return;

        //time subtracts by 1 every second.
        timeLeft -= Time.deltaTime;

        //if the timer hits 0 run these lines
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            isRunning = false;
            timerText.text = "00:00";
            ShowMissionFailed();
            return;
        }

        int totalSeconds = (int)timeLeft;
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        string minText = minutes.ToString();
        string secText = seconds.ToString();

        if (minutes < 10)
        {
            minText = "0" + minutes;
        }

        if (seconds < 10)
        {
            secText = "0" + seconds;
        }

        timerText.text = minText + ":" + secText;
    }
    //function responsible for running the mission failed panel when the player fails the mission.
    private void ShowMissionFailed()
    {
        if (missionFailedPanel != null)
        {
            missionFailedPanel.SetActive(true);

            Time.timeScale = 0f; //freeze the game
        }
    }

    //Used for the Retry Button so the game reloads.
    public void RetryGame()
    {
        Time.timeScale = 1f; //unfreeze game
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //load the scene
    }

}
