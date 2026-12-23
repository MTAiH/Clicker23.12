using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;

public class Secret : MonoBehaviour
{
    public GameObject TutorialBuy;
    public GameObject TutorialClick;
    public GameObject SecrectDuck;
    public GameObject SecrectTurkey;
    public GameObject SecrectOstrich;
    void Update()
    {
        if (Clicke.LvlClike >= 2 )
        {
            TutorialBuy.SetActive(false);
        }
            if (Eggs.eggScore >= 1 )
        {
            TutorialClick.SetActive(false);
        }
        if (Eggs.eggScore >= 700)
        {
            SecrectDuck.SetActive(false);
        }
        if (Eggs.eggScore >= 7000)
        {
            SecrectTurkey.SetActive(false);
        }
        if (Eggs.eggScore >= 20000)
        {
            SecrectOstrich.SetActive(false);
        }
    }
}
