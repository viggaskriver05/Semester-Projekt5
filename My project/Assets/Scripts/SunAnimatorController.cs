using UnityEngine;

public class SunAnimatorController : MonoBehaviour
{
    [Tooltip("The object where the Sun animator is on. This case Directional Light")]
    [SerializeField] Animator sunAnimator;

    public void StartSunAnimation()
    {
        sunAnimator.SetBool("SunMoves", true);
    }
    

}
