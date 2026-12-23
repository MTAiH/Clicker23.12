using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Eggs : MonoBehaviour
{
    public static ulong eggScore = 0;
    public Text ScoreText;
    public float num = 0;

    void Update()
    {
        num = eggScore;
        if(num >= 1000000000000)
        {
            num = num / 1000000000000;
            ScoreText.text = num.ToString("F1") + " T eggs";
        }
        if (num >= 1000000000)
        {
            num = num / 1000000000;
            ScoreText.text = num.ToString("F1") + " B eggs";
        }
        else if (num >= 1000000)
        {
            num = num / 1000000;
            ScoreText.text = num.ToString("F1") + " M eggs";
        }
        else if (num >= 1000)
        {
            num = num / 1000;
            ScoreText.text = num.ToString("F1") + " K eggs";
        }
        else
        {
            ScoreText.text = num + " eggs ";
        }
    }
}