// [Obsolete]
/*
using System;
using System.Collections;
using System.Collections.Generic;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : Health
{
    [SerializeField] private GameObject _visualPrefab;
    [SerializeField] private RectTransform _crosshairRectTransform;
    [SerializeField] private Image _crosshairImage;
    [SerializeField] private Sprite _crosshairSprite;


    private void Start() {
        _crosshairRectTransform = GameManager.Instance.crosshair.GetComponent<RectTransform>();
        _crosshairImage = GameManager.Instance.crosshair.GetComponent<Image>();
        _crosshairSprite = GameManager.Instance.crossImage;
    }

    /// <summary>
    /// Damages the enemy, passing in the position of the hit for visual/audio feedback
    /// </summary>
    /// <param name="amount">The damage amount</param>
    /// <param name="hitPosition">The position where the damage was applied</param>
    public void Damage(float amount, Vector3 hitPosition)
    {
        if (!CurrentlyHasImmunityFrames)
        {
            if (_damageBehaviourPositional is IDamageablePositional positional)
            {
                positional.Damage(this, amount, hitPosition, _visualPrefab);
                SwitchCrosshairSprite(_crosshairSprite, 0.2f);
            }
            else
            {
                // Fallback for behaviours that don't support positional damage
               //_damageBehaviour.Damage(this, amount);
            }
        }

        if (!CurrentlyHealing && canRegenerateHealth)
        {
            StartCoroutine(_regenerationBehaviour.Regenerate(this));
        }

        if (!CurrentlyHasImmunityFrames && canHaveImmunityFrames)
        {
            StartCoroutine(_immunityFrameBehaviour.ImmunityFrames(this, immunityFramesDuration));
        }

        if (CurrentHealth <= 0)
        {
            _deathBehaviour.Die(this);
        }
    }
    
    /// <summary>
    /// Switches the crosshair image 
    /// </summary>
    /// <param name="newSprite">The sprite to switch to temporarily</param>
    /// <param name="duration">How long to show the new sprite</param>
    public void SwitchCrosshairSprite(Sprite newSprite, float duration = 0.2f)
    {
        var death = CurrentHealth <= 0;
        StartCoroutine(SwitchCrosshairRoutine(newSprite, duration, death));
    }

   
    private IEnumerator SwitchCrosshairRoutine(Sprite newSprite, float duration, bool death)
    {
        _crosshairImage.sprite = newSprite;
        _crosshairImage.rectTransform.sizeDelta = new Vector2(25, 25);
        if(death)
        {
            _crosshairImage.color = Color.red;
        }
        yield return new WaitForSeconds(duration);
        _crosshairImage.rectTransform.sizeDelta = new Vector2(5, 5);    
        _crosshairImage.sprite = null;
        
        if(death)
        {
            _crosshairImage.color = Color.white;
        }
    }
}
*/
