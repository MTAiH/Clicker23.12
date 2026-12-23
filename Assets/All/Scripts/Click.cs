using NUnit.Framework.Internal;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Clicke : MonoBehaviour
{
    public static ulong LvlClike = 1;
    public ulong priceClick = 50;
    public Text PriceText;
    public Text LvlText;
    public AudioSource button;
    public AudioClip Button;
    public float num = 0;
    public void click()
    {
        Eggs.eggScore = Eggs.eggScore + LvlClike;
    }
    public void buy()
    {
        if (Eggs.eggScore >= priceClick && LvlClike <= 4)
        {
            LvlClike += 1;
            Eggs.eggScore -= priceClick;
            priceClick = priceClick / 2 * LvlClike + priceClick;
            button.PlayOneShot(Button);
        }
        else if (Eggs.eggScore >= priceClick)
        {
            LvlClike += 1;
            Eggs.eggScore -= priceClick;
            priceClick = priceClick / 2 + priceClick;
            button.PlayOneShot(Button);
        }
        
    }
    void Update()
    {
        num = priceClick;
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
        LvlText.text = LvlClike + " Lvl";
    }
}