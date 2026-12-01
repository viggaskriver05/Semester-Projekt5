using Mono.Cecil.Cil;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationManager : MonoBehaviour
{ //Help from ChatGPT for this
    [Tooltip("The gameobject which has the TriggerAudio script")]
    [SerializeField] TriggerAudio soundTriggerObject;
    [SerializeField] AnimationEvent[] animationEvents;

    private void OnEnable()
    {
        if (soundTriggerObject != null)
        {
            soundTriggerObject.OnLineStarted += PlayAnimation;
        }
    }

    private void OnDisable()
    {
        if (soundTriggerObject != null)
        { 
            soundTriggerObject.OnLineStarted -= PlayAnimation;
        }
    }

    public void PlayAnimation(AudioObject audio)
    {
        foreach (AnimationEvent animationEvent in animationEvents)
        {
            if (animationEvent.audioObject == audio)
            {
                animationEvent.animationToPlay.Invoke();
            }
        }
    }

}