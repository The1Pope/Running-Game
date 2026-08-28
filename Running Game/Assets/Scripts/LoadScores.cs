using TMPro;
using UnityEngine;

public class LoadScores : MonoBehaviour
{
    public TMP_Text score1, score2, score3, name1, name2, name3;

    void Start()
    {
        LoadScoreText(score1, "Score1");
        LoadScoreText(score2, "Score2");
        LoadScoreText(score3, "Score3");

        LoadNameText(name1, "Name1");
        LoadNameText(name2, "Name2");
        LoadNameText(name3, "Name3");
    }

    void LoadScoreText(TMP_Text text, string key)
    {
        float score = PlayerPrefs.GetFloat(key, 0);

        if (score <= 0 || score >= 1000f)   // Empty or placeholder
        {
            text.text = "---";
            return;
        }

        // FORMAT SCORE TO MM:SS
        string minutes = Mathf.Floor(score / 60).ToString("00");
        string seconds = (score % 60).ToString("00");
        text.text = $"{minutes}:{seconds}";
    }

    void LoadNameText(TMP_Text text, string key)
    {
        string playerName = PlayerPrefs.GetString(key, "");
        text.text = playerName == "" ? "---" : playerName;
    }
}