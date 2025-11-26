using UnityEngine;

public class RemoveUi : MonoBehaviour
{
    public static RemoveUi Instance;
    
    public bool IsUIHidden { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
        {
            ToggleUI();
        }
    }
    
    public void ToggleUI()
    {
        IsUIHidden = !IsUIHidden;
        
        if (IsUIHidden)
        {
            // Hide UI elements
            foreach (var uiElement in FindObjectsOfType<Canvas>(true))
            {
                uiElement.enabled = false;
            }
        }
        else
        {
            // Show UI elements
            foreach (var uiElement in FindObjectsOfType<Canvas>(true))
            {
                uiElement.enabled = true;
            }
        }
        
        Debug.Log("UI Hidden: " + IsUIHidden);
    }
}
