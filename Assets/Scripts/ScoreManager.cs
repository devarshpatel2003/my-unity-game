using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score = 0;
    public TMP_Text scoreText;
    public int shotsFired = 0;
    public int targetsHit = 0;
    public float accuracy = 0f;
    public TMP_Text shotText;
    public TMP_Text hitsText;
    public TMP_Text accuracyText;

    void Awake()
    {
        instance = this;
    }
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "SCORE: " + score;
    }

    public void AddShot()
    {
        shotsFired++;
        shotText.text = "SHOTS: " + shotsFired;

        UpdateAccuracy();
    }

    public void AddHit()
    {
        targetsHit++;
        hitsText.text = "HITS: " + targetsHit;  

        UpdateAccuracy();
    }

    public void UpdateAccuracy()
    {
        if (shotsFired > 0)
        {
            accuracy = (float)targetsHit / shotsFired * 100f;
        }
        else
        {
            accuracy = 0f;
        }
        accuracyText.text = "ACCURACY: " + Mathf.RoundToInt(accuracy) + "%";
    }
}
