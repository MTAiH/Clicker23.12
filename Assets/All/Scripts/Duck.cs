using System.Xml;
using NUnit.Framework.Internal;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Duck : MonoBehaviour
{
    public Text timerText;
    public float timerScore = 10f;
    public ulong LvlDuck = 0;
    public ulong priceDuck = 1000;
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
            LvlDuck += 1;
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
        else
        {
            PriceText.text = num + " eggs ";
        }
        LvlText.text = LvlDuck + "  Lvl";
        if (LvlDuck >= 1)
        {
            if (timerScore <= 0)
            {
                Eggs.eggScore += LvlDuck*80;
                timerScore += 10;
            }
            else
            {
                timerScore -= Time.deltaTime;
            }
            timerText.text = timerScore.ToString("F1") + " s";
        }
        numSecond = LvlDuck * 80;
        if (numSecond >= 1000)
        {
            numSecond = numSecond / 1000;
            SEgg.text = numSecond.ToString("F1") + " K / 10s";
        }
        else
        {
            SEgg.text = numSecond + " Eggs / 10s";
        }
    }
}