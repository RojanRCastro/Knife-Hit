using System;
using UnityEngine;

public class LogHealth : MonoBehaviour
{
    public int maxhit = 6;
    public int currentHitts;

    public GameObject splitEffectPrefab;
    //public GameObject nextHitPrefab;

    private LogFeedback logFeedback;

    private void Start()
    {
        currentHitts = 0;
        logFeedback = GetComponent<LogFeedback>();
    }

    public void OnKnifeHit()
    {
        currentHitts++;
        logFeedback?.PlayFeedBack();

        if (currentHitts >= maxhit)
        {
            splitlog();
        }
    }

    private void splitlog()
    {
        if (splitEffectPrefab)
        Instantiate(splitEffectPrefab, transform.position, Quaternion.identity);
        //if (nextHitPrefab)
        //Instantiate(nextHitPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
