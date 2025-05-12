using UnityEngine;

/// <summary>
/// Called through the animator to disable objects
/// </summary>
public class ToggleGameObject : StateMachineBehaviour
{
    /// <summary>
    /// The target GameObject to alter
    /// </summary>
    public GameObject targetGameObject;
    
    /// <summary>
    /// The type of toggle to perform
    /// </summary>
    public enum ToggleType
    {
        Enter, Exit
    }
    
    /// <summary>
    /// The name of the game object
    /// </summary>
    public string gameObjectName;
    
    /// <summary>
    /// The toggle type
    /// </summary>
    public ToggleType toggleType;
    
    /// <summary>
    /// Whether to toggle the game object to active or inactive
    /// </summary>
    public bool toggleToActiveState;
    
    
    /// <summary>
    /// OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    /// </summary>
    /// <param name="animator">The Animator component</param>
    /// <param name="stateInfo">Information about the animator state</param>
    /// <param name="layerIndex">The index of the layer</param>
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(toggleType != ToggleType.Enter) return;
        var gameObject = FindChildInHierarchy(animator.gameObject, gameObjectName);
        SetActive(gameObject, toggleToActiveState);
    }

    /// <summary>
    /// Sets the active state of the game object
    /// </summary>
    /// <param name="gameObject">The game object</param>
    /// <param name="flag">The state to set the object to</param>
    private static void SetActive(GameObject gameObject, bool flag)
    {
        if (gameObject != null)
        {
            gameObject.SetActive(flag);
        }
    }

    /// <summary>
    /// Find the object in the scene hierarchy
    /// </summary>
    /// <param name="parent">The parent object</param>
    /// <param name="objectName">The name of the game object</param>
    /// <returns>The transform of the game object</returns>
    private GameObject FindChildInHierarchy(GameObject parent, string objectName)
    {
        Transform[] transformArray = parent.GetComponentsInChildren<Transform>(true);
        foreach (Transform transform in transformArray)
        {
            if (transform.name == objectName)
            {
                return transform.gameObject;
            }
        }
        return null;
    }

    /// <summary>
    /// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    /// </summary>
    /// <param name="animator">The Animator component</param>
    /// <param name="stateInfo">Information about the animator state</param>
    /// <param name="layerIndex">The index of the layer</param>
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(toggleType != ToggleType.Exit) return;
        var gameObject = FindChildInHierarchy(animator.gameObject, gameObjectName);
        SetActive(gameObject, toggleToActiveState);
    }
}
