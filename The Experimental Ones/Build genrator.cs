using UnityEngine;

/// <summary>
/// Build generator class that handles the instantiation of blocks in the game. [Obsolete] [RenameScript]
/// </summary>
public class Buildgenrator : MonoBehaviour
{ 
    // TODO: [RenameVariables]
    private static Buildgenrator _instance;
    
    /// <summary>
    /// The prefab to build
    /// </summary>
    public GameObject blockPrefab;
    
    /// <summary>
    /// The L prefab
    /// </summary>
    public GameObject LPrefab;
    
    /// <summary>
    /// The cylinder prefab
    /// </summary>
    public GameObject cylinderPrefab;
    
    /// <summary>
    /// Whether the prefab is a block
    /// </summary>
    [SerializeField] public bool isBlock;
    
    /// <summary>
    /// Whether the prefab is an L
    /// </summary>
    [SerializeField] public bool isL;
    
    /// <summary>
    /// Whether the prefab is a cylinder
    /// </summary>
    [SerializeField] public bool iscylinder;

    /// <summary>
    /// Depending on the key press the prefab will be set to the block, L or cylinder
    /// </summary>
    private void Update()
    { 
        if (Input.GetKeyDown(KeyCode.J))
        {
            isBlock = true;
            isL = false;
            iscylinder = false;
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            isBlock = false;
            isL = true;
            iscylinder = false;
        }
        if (Input.GetKeyDown(KeyCode.U))
        {
            isBlock = false;
            isL = false;
            iscylinder = true;
        }
    }
    
    /// <summary>
    /// Provides access to the singleton instance
    /// </summary>
    public static Buildgenrator Instance
    {
        get
        {
            // If the instance doesn't exist, try to find it in the scene
            if (_instance == null)
            {
                _instance = FindObjectOfType<Buildgenrator>();

                // If it's still null, we create a new one (optional, depending on your use case)
                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject("Buildgenerator");
                    _instance = singletonObject.AddComponent<Buildgenrator>();
                }
            }

            return _instance;
        }
    }

    /// <summary>
    /// Setup and initialise the singleton instance
    /// </summary>
    private void Start()
    {
        // Make sure only one instance exists, and set it to not destroy on load (if needed)
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);  // This will keep the object across scene loads
        }
    }

    /// <summary>
    /// Instantiate the prefab at the given position
    /// </summary>
    /// <param name="position">The position to spawn the block</param>
    /// <param name="BuildObjecct">The object that is being built</param>
    public void BuildABlock(Vector3 position, GameObject BuildObjecct)
    {
        Vector3 offsetPosition = new Vector3(position.x, position.y + 0.5f, position.z);
        Vector3 roundedPosition = new Vector3(
            Mathf.Round(offsetPosition.x),
            Mathf.Round(offsetPosition.y),
            Mathf.Round(offsetPosition.z)
        );

        // Instantiate the selected block prefab
        Instantiate(BuildObjecct, roundedPosition, Quaternion.identity);
    }
}
