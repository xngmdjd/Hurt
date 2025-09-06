using UnityEngine;
using TMPro;

public class GameClock : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText = null;
    [SerializeField] private TextMeshProUGUI dateText = null;

    private void OnEnable()
    {
        EventHandler.AdvanceGameMinuteEvent += UpdateTime;
    }

    private void OnDisable()
    {
        EventHandler.AdvanceGameMinuteEvent -= UpdateTime;
    }

    private void UpdateTime(int gameDay, int gameHour, int gameMinute, int gameSecond)
    {
        gameMinute = gameMinute - (gameMinute % 10);

        string ampm = "";
        string minute;

        if(gameHour >= 12)
        {
            ampm = "pm";
        }
        else
        {
            ampm = "am";
        }
        if(gameHour >= 13)
        {
            gameHour -= 12;
        }

        if(gameMinute < 10)
        {
            minute = "0" + gameMinute.ToString();
        }
        else
        {
            minute = gameMinute.ToString();
        }
            string time = gameHour.ToString() + " : " + minute + ampm;

        timeText.SetText(time);
        dateText.SetText(gameDay.ToString());
    }
}
