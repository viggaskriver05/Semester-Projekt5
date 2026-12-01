using System.Collections.Generic;
using UnityEngine;

public class GalaWalkingTracks : MonoBehaviour
{ // Help from: https://www.youtube.com/watch?v=oaFJBP4Ld7k

    public List<GameObject> walktracks;

    [Header("Galatea speed")]
        [Tooltip("The speed Galatea will be moving towards the trackpoints")]
        [SerializeField] float walkingSpeed;

        [Tooltip("The speed when Galatea turns towards a trackpoint")]
        [SerializeField] float turnSpeed;

    [Header("Animator")]
        [Tooltip("The object where the Galatea animator is on. This case GalateaModel2")]  
        [SerializeField] Animator galaAnimator;

    private bool galaWalking = false;

    int index = 0;

    public void GalaStartWalking()          //Help from ChatGPT to setup a method that can be called when it is suppose to
     {
        galaWalking = true;
        galaAnimator.SetBool("GalaWalking", true);

    }

    void Update()
    {
        if (!galaWalking)
            return; 

        Vector3 destination = walktracks[index].transform.position;

        Vector3 direction = destination - transform.position;           //ChatGPT helped with this. Makes Galatea turn the right direction 
            if (direction != Vector3.zero)                              //(the models forward direction which is on the z-axis, the blue arrow) when walking.
        {                                                               //She will also be turning nicely instead of snappy, and then turnSpeed is how fast that nicely turn should be.
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

        Vector3 newPos = Vector3.MoveTowards(transform.position, destination, walkingSpeed * Time.deltaTime);
        transform.position = newPos;

        float distance = Vector3.Distance(transform.position, destination);
            if (distance <= 0.05)
            {
                if (index < walktracks.Count - 1)
                {
                    index++;
                }
                else 
                {
                galaWalking = false;
                galaAnimator.SetBool("GalaWalking", false);
            }
            }
           
    }
}
