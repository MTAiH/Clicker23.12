using System.Xml;
using NUnit.Framework.Internal;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Chiken : MonoBehaviour
{
    public Text timerText;
    public float timerScore = 1f;
    public ulong LvlChiken = 0;
    public ulong priceChiken = 200;
    public Text PriceText;
    public Text LvlText;
    public Text SEgg;
    public AudioSource buttonSf;
    public AudioClip ButtonSx;
    public float num = 0;
public void buy()
{
    if (Eggs.eggScore >= priceChiken)
    {
            LvlChiken += 1;
        Eggs.eggScore -= priceChiken;
        priceChiken = priceChiken / 4 + priceChiken;
            buttonSf.PlayOneShot(ButtonSx);
    }

}
void Update()
{
    num = priceChiken;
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
        PriceText.text = num.ToString("F2") + " K eggs ";
    }
    else
    {
        PriceText.text = num + " eggs ";
    }
        LvlText.text = LvlChiken + "  Lvl";
        if (LvlChiken >= 1)
        {
            if (timerScore <= 0)
            {
                Eggs.eggScore += LvlChiken;
                timerScore += 1;
            }
            else
            {
                timerScore -= Time.deltaTime;
            }
            timerText.text = timerScore.ToString("F1") + " s";
        }
        SEgg.text = LvlChiken + " Eggs / s";
}
}