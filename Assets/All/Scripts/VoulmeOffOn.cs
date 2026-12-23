using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using static Unity.VisualScripting.Member;
using System.Threading;
public class VoulmeOffOn : MonoBehaviour
{
    public AudioSource source;
    public AudioClip egg;
    public bool muted;
    public void OffAndOn()
    {
        muted = ! muted;
        source.mute = muted;
    }
     public void ClickOnegg()
    {
        source.PlayOneShot(egg);
    }
    
}
