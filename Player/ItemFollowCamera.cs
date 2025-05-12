using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scripts that follow camera with offset
/// </summary>
public class ItemFollowCamera : MonoBehaviour {
    /// <summary>
    /// The transform of the camera to follow
    /// </summary>
    public Transform cameraTransform;  
    
    /// <summary>
    /// Position offset for the item
    /// </summary>
    public Vector3 positionOffset;     
    
    /// <summary>
    /// Rotation offset for the item
    /// </summary>
    public Vector3 rotationOffset;
    
    /// <summary>
    /// Flag to reset the rotation on start
    /// </summary>
    public bool resetRotationOnStart = true;
    
    /// <summary>
    /// Duration for lerping to new position and rotation
    /// </summary>
    [Header("Lerp Settings")]
    public float lerpDuration = 1f;  

    /// <summary>
    /// Flag to indicate if the item is lerping to a new position and rotation
    /// </summary>
    public bool isLerping = false;
    
    //Internal variables
    private float _lerpStartTime;
    private Vector3 _startLerpPositionOffset;
    private Vector3 _targetLerpPositionOffset;
    private Vector3 _startLerpRotationOffset;
    private Vector3 _targetLerpRotationOffset;

    /// <summary>
    /// Reset the rotation offset on start if the flag is set
    /// </summary>
    private void Start() {
        if (resetRotationOnStart)
        {
            rotationOffset = Vector3.zero;
        }
    }

    /// <summary>
    /// Handles the lerping and following of the camera
    /// </summary>
    private void LateUpdate() {
        if (isLerping) {
            LerpToNewPositionAndRotation();
        } else {
            FollowCamera(positionOffset, rotationOffset);
        }
    }
    
    /// <summary>
    /// Reset the offsets to the specified values.
    /// </summary>
    /// <param name="pos">The offset position</param>
    /// <param name="rot">The offset rotation</param>
    public void ResetOffsets(Vector3 pos, Vector3 rot) {
        positionOffset = pos;
        rotationOffset = rot;
    }


    /// <summary>
    /// Follow the camera, setting position and rotation with offsets.
    /// </summary>
    /// <param name="pos">Position to follow at</param>
    /// <param name="rot">Rotation to follow at</param>
    private void FollowCamera(Vector3 pos, Vector3 rot) {
        if (cameraTransform == null) return;
        transform.position = cameraTransform.position + cameraTransform.TransformDirection(pos);
        transform.rotation = cameraTransform.rotation * Quaternion.Euler(rot);
    }

    
    /// <summary>
    /// Starts a lerp to a new position and rotation offset over time, relative to the camera's current position.
    /// </summary>
    /// <param name="newPositionOffset">The pos offset</param>
    /// <param name="newRotationOffset">The rot offset</param>
    /// <param name="duration">The duration of lerp</param>
    public void StartLerpToNewPositionAndRotation(Vector3 newPositionOffset, Vector3 newRotationOffset, float duration) {
        isLerping = true;
        _lerpStartTime = Time.unscaledTime;
        lerpDuration = duration;

        // Record the starting offset values
        _startLerpPositionOffset = positionOffset;
        _startLerpRotationOffset = rotationOffset;

        // Set the target offsets to the new values
        _targetLerpPositionOffset = newPositionOffset;
        _targetLerpRotationOffset = newRotationOffset;
    }

    /// <summary>
    /// Lerps to the new position and rotation offsets over the specified duration, while still following the camera.
    /// </summary>
    private void LerpToNewPositionAndRotation() {
        var elapsed = Time.unscaledTime - _lerpStartTime;
        var t = Mathf.Clamp01(elapsed / lerpDuration); 
        var currentLerpPositionOffset = Vector3.Lerp(_startLerpPositionOffset, _targetLerpPositionOffset, t);
        var currentLerpRotationOffset = Vector3.Lerp(_startLerpRotationOffset, _targetLerpRotationOffset, t);
        
        FollowCamera(currentLerpPositionOffset, currentLerpRotationOffset);
        
        if (t >= 1f) {
            isLerping = false;

            // Update the primary offsets to the final values after the lerp completes
            positionOffset = _targetLerpPositionOffset;
            rotationOffset = _targetLerpRotationOffset;
        }
    }
}
