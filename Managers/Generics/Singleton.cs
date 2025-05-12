using UnityEngine;

//https://community.gamedev.tv/t/simple-generic-singleton/214001

/// <summary>
/// Singleton class that can be used for any MonoBehaviour
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour {

    /// <summary>
    /// The instance of the singleton
    /// </summary>
    public static T Instance { get; private set; }
    
    /// <summary>
    /// On awake, destroy the object if there is already an instance
    /// </summary>
    protected virtual void Awake() {
        if (Instance != null) {
            Destroy(this);
            return;
        }

        //Set the instance to this
        Instance = this as T;
    }
}