using System.Collections;
using System.Collections.Generic;
using Audio;
using Managers;
using UnityEngine;

/// <summary>
/// This class is used to play the animation of the comm breaker when it is passed.
/// </summary>
public class CommBreaker : BreakerScript
{
    [SerializeField] private float lightChangeInterval = 0.1f;          //The interval between each light change
    [SerializeField] private List<LightChangeTarget> targets = new();   //The targets to change the material of
    [SerializeField] private Material materialToSet;                    //The material to set the lights to
    [SerializeField] private Sound sound;                           //The sound clip to play when the breaker is passed
    
    /// <summary>
    /// Runs the override method for when the breaker is passed.
    /// </summary>
    public override void PassedBreaker()
    {
        anim.Play();
        AudioManager.Instance.PlayClipAtPoint(sound, transform.position);
        StartCoroutine(LightChange());
    }
    
    /// <summary>
    /// Changes the material of the lights in the comm station.
    /// </summary>
    /// <returns>Enumerator that waits for the LightChangeInterval before continuing</returns>
    private IEnumerator LightChange()
    {
        //For each target, set the material of the target renderers to the material to set
        foreach (var target in targets)
        {
            foreach (var objectRenderer in target.targetRenderers)
            {
                if (objectRenderer == null) continue;
                objectRenderer.materials = new [] { materialToSet };
                
            }
            yield return new WaitForSeconds(lightChangeInterval);
        }
    }

    /// <summary>
    /// Called to instantly change materials of lights by save system.
    /// </summary>
    public void LoadLightChange()
    {
        foreach (var target in targets)
        {
            foreach (var objectRenderer in target.targetRenderers)
            {
                if (objectRenderer == null) continue;
                objectRenderer.materials = new [] { materialToSet };
            }
        }
    }
    
    /// <summary>
    /// A class that holds the target renderers
    /// </summary>
    [System.Serializable]
    public class LightChangeTarget
    {
        public List<Renderer> targetRenderers = new();
    }
}
