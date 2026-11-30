using System.Collections.Generic;
using UnityEngine;

public class GalaWalkingTracks : MonoBehaviour
{ // Help from: https://www.youtube.com/watch?v=oaFJBP4Ld7k

    public List<GameObject> walktracks;

    [SerializeField] float walkingSpeed;
    [SerializeField] float turnSpeed;

    int index = 0;

    void Start()
    {
        
    }

    void Update()
    {
        Vector3 destination = walktracks[index].transform.position;

        Vector3 direction = destination - transform.position;
            if (direction != Vector3.zero)
            {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

        Vector3 newPos = Vector3.MoveTowards(transform.position, destination, walkingSpeed * Time.deltaTime);
        transform.position = newPos;

        float distance = Vector3.Distance(transform.position, destination);
            if (distance <= 0.05)
            {
                if(index < walktracks.Count-1)
                index++;
            }
    }
}
