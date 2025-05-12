using Managers.SingletonManagers;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sirenix.OdinInspector;

/// <summary>
/// Handles the objective waypoint on the UI
/// </summary>
public class ObjectiveMarker : MonoBehaviour
{
    /// <summary>
    /// Objective target position
    /// </summary>
    [Header("DO NOT TOUCH")]
    public Vector3 objectiveTarget;
    
    /// <summary>
    /// Objective identifier
    /// </summary>
    public int objectiveIdentifier;
    private int _cachedObjectiveIdentifier = 9999; // Random number to prevent immediate destruction
    private int _objectiveSceneToDisplay; 
    
    /// <summary>
    /// Objective scene to display
    /// </summary>
    public int ObjectiveSceneToDisplay
    {
        get => _objectiveSceneToDisplay;
        set => _objectiveSceneToDisplay = value;
    }
    
    [Header("References & Settings")]
    [SerializeField] private Image objectiveMarkerImage;
    [SerializeField] private TMP_Text distanceFromObjectiveText;
    [SerializeField] private TMP_Text objectiveMarkerTitleText;
    [SerializeField] private Vector3 objectiveMarkerOffset;
    [SerializeField] private float edgePadding = 20f; // Padding from screen edges
    
    private Camera _mainCamera;

    /// <summary>
    /// On enable, subscribe to the scene loaded event
    /// </summary>
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        CheckScene();
    }

    /// <summary>
    /// On disable, unsubscribe from the scene loaded event
    /// </summary>
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// On scene loaded, check the scene
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="mode"></param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CheckScene();
    }

    /// <summary>
    /// Grabs the appropriate references and subscribes to the objective completion event
    /// </summary>
    private void Awake()
    {
        _mainCamera = Camera.main; // Ensure we're using the main camera
        objectiveMarkerImage = gameObject.GetComponent<Image>();
        distanceFromObjectiveText = gameObject.GetComponentInChildren<TMP_Text>();
        objectiveMarkerTitleText = gameObject.GetComponentsInChildren<TMP_Text>()[1];

        ProgressionManager.OnObjectiveCompletion += OnObjectiveComplete;
        CheckScene();
    }
    
    /// <summary>
    /// On destroy, unsubscribe from the objective completion event
    /// </summary>
    private void OnDestroy()
    {
        // Unsubscribe from the event
        ProgressionManager.OnObjectiveCompletion -= OnObjectiveComplete;
    }

    /// <summary>
    /// Destroys the objective waypoint when the objective is completed
    /// </summary>
    /// <param name="sentObjectiveIdentifier">The objective identifer</param>
    private void OnObjectiveComplete(int sentObjectiveIdentifier)
    {
        // So if we load back in and the obj was completed it will be removed via Update
        // If we have an if check here to see if they match instead of in update it does not make it into the if statement
        _cachedObjectiveIdentifier = sentObjectiveIdentifier;
        
        // This is for objs completed after loading back in and on first load
        var objID = sentObjectiveIdentifier;
        if (objID == objectiveIdentifier)
        {
            _cachedObjectiveIdentifier = objID;
            //Debug.LogError(_cachedObjectiveIdentifier + "in ObjComplete");
            Destroy(gameObject);
        }
        CheckScene();
    }
    

    /// <summary>
    /// Sets the objective scene to display
    /// </summary>
    [Button]
    private void CheckScene()
    {
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex != _objectiveSceneToDisplay)
        {
            objectiveMarkerImage.enabled = false;
            distanceFromObjectiveText.enabled = false;
            objectiveMarkerTitleText.enabled = false;
        }
        else
        {
            objectiveMarkerImage.enabled = true;
            distanceFromObjectiveText.enabled = true;
            objectiveMarkerTitleText.enabled = true;
        }
    }
    
    /// <summary>
    /// Set the objective target
    /// </summary>
    /// <param name="target"></param>
    public void SetObjectiveTarget(Vector3 target)
    {
        if (target == null)
        {
            Debug.Log($"{name}s objective target is null");
            return;
        }
        
        Debug.Log(target);
        objectiveTarget = target;
    }

    /// <summary>
    /// Checks the scene and sets the objective target
    /// </summary>
    private void Start()
    {
        CheckScene();
    }

    /// <summary>
    /// Handles the objective waypoint's position and distance text
    /// </summary>
    private void Update()
    {
        if (objectiveIdentifier == _cachedObjectiveIdentifier)
        {
            Destroy(gameObject);
        }

        /*if (!objectiveMarkerImage.enabled || objectiveTarget == null)
        {
            return;
        }*/

        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex != _objectiveSceneToDisplay)
        {
            return;
        }
        
        // Calculate the screen bounds, including padding
        var markerWidth = objectiveMarkerImage.GetPixelAdjustedRect().width;
        var markerHeight = objectiveMarkerImage.GetPixelAdjustedRect().height;

        var minimumX = edgePadding + markerWidth / 2;
        var maximumX = Screen.width - minimumX;

        var minimumY = edgePadding + markerHeight / 2;
        var maximumY = Screen.height - minimumY;

        // Get the marker position in screen space
        Vector2 screenPos = _mainCamera.WorldToScreenPoint(objectiveTarget + objectiveMarkerOffset);

        // Check if the target is behind the camera
        var toTarget = objectiveTarget - GameManager.Instance.playerCam.transform.position;
        if (Vector3.Dot(toTarget, GameManager.Instance.playerCam.transform.forward) < 0)
        {
            // Determine the side of the screen based on the cross product
            var cameraRight = GameManager.Instance.playerCam.transform.right;
            var side = Vector3.Dot(toTarget, cameraRight); // Positive = right, Negative = left

            // Snap horizontally to the appropriate edge
            if (side > 0)
            {
                screenPos.x = maximumX;
            }
            else
            {
                screenPos.x = minimumX;
            }

            // Snap vertically to the closest vertical edge
            screenPos.y = Mathf.Clamp(screenPos.y, minimumY, maximumY);
        }

        // Clamp the marker position within the visible screen bounds
        screenPos.x = Mathf.Clamp(screenPos.x, minimumX, maximumX);
        screenPos.y = Mathf.Clamp(screenPos.y, minimumY, maximumY);

        // Update the marker's position
        objectiveMarkerImage.transform.position = screenPos;

        // Update the distance text
        distanceFromObjectiveText.text = (int)Vector3.Distance(objectiveTarget, GameManager.Instance.playerCam.transform.position) + "M";
    }
}
