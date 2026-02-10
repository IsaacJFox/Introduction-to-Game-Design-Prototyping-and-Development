using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    static private TMP_Text _UI_TEXT;
    static private int _SCORE;

    void Awake()
    {
        _UI_TEXT = GetComponent<TMP_Text>();

        if (PlayerPrefs.HasKey("HighScore"))
            _SCORE = PlayerPrefs.GetInt("HighScore");
        else
            _SCORE = 0;

        _UI_TEXT.text = "High Score: " + _SCORE.ToString("#,0");
    }

    static public int SCORE
    {
        get { return _SCORE; }
        private set
        {
            _SCORE = value;
            PlayerPrefs.SetInt("HighScore", value);
            if (_UI_TEXT != null)
                _UI_TEXT.text = "High Score: " + value.ToString("#,0");
        }
    }

    static public void TRY_SET_HIGH_SCORE(int scoreToTry)
    {
        if (scoreToTry > SCORE)
            SCORE = scoreToTry;
    }
}