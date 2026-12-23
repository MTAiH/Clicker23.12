using System.Xml;
using NUnit.Framework.Internal;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Turkey : MonoBehaviour
{
    public Text timerText;
    public float timerScore = 20f;
    public ulong LvlTurkey = 0;
    public ulong priceDuck = 10000;
    public Text PriceText;
    public Text LvlText;
    public Text SEgg;
    public AudioSource buttonSf;
    public AudioClip ButtonSx;
    public float num = 0;
    public float numSecond = 0;
    public void buy()
    {
        if (Eggs.eggScore >= priceDuck)
        {
            LvlTurkey += 1;
            Eggs.eggScore -= priceDuck;
            priceDuck = priceDuck / 4 + priceDuck;
            buttonSf.PlayOneShot(ButtonSx);
        }

    }
    void Update()
    {
        num = priceDuck;
        if (num >= 1000000000000)
        {
            num = num / 1000000000000;
            PriceText.text = num.ToString("F2") + " T eggs";
        }
        if (num >= 1000000000)
        {
            num = num / 1000000000;
            PriceText.text = num.ToString("F2") + " B eggs";
        }
        else if (num >= 1000000)
        {
            num = num / 1000000;
            PriceText.text = num.ToString("F2") + " M eggs";
        }
        else if (num >= 1000)
        {
            num = num / 1000;
            PriceText.text = num.ToString("F2") + " K eggs";
        }
        LvlText.text = LvlTurkey + "  Lvl";
        if (LvlTurkey >= 1)
        {
            if (timerScore <= 0)
            {
                Eggs.eggScore += LvlTurkey * 600;
                timerScore += 20;
            }
            else
            {
                timerScore -= Time.deltaTime;
            }
            timerText.text = timerScore.ToString("F1") + " s";
        }
        numSecond = LvlTurkey * 600;
        if (numSecond >= 1000000000000)
        {
            numSecond = numSecond / 1000000000000;
            SEgg.text = numSecond.ToString("F1") + " T / 20s";
        }
        if (numSecond >= 1000000000)
        {
            numSecond = numSecond / 1000000000;
            SEgg.text = numSecond.ToString("F1") + " B / 20s";
        }
        else if (numSecond >= 1000000)
        {
            numSecond = numSecond / 1000000;
            SEgg.text = numSecond.ToString("F1") + " M / 20s";
        }
        else if (numSecond >= 1000)
        {
            numSecond = numSecond / 1000;
            SEgg.text = numSecond.ToString("F1") + " K / 20s";
        }
        else
        {
            SEgg.text = numSecond + " Eggs / 20s";
        }
    }
}