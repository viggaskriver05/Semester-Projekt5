using UnityEngine;
using System.Collections;

public class DelayOnHandReachOut : MonoBehaviour
{
    [Tooltip("The object where the Galatea animator is on. This case GalateaModel2")]
    [SerializeField] Animator galaAnimator;
    [SerializeField] float delayOnAnimation;

    public void StartHandReachOut()
    {
        StartCoroutine(DelayOnHandReachAnimation());
    }

    IEnumerator DelayOnHandReachAnimation()
    { 
        yield return new WaitForSeconds(delayOnAnimation);
        galaAnimator.SetTrigger("GalaHandReach");
    }
}
