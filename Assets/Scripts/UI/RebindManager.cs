using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class RebindManager : MonoBehaviour
{
   [SerializeField] private InputReader inputReader;
    private InputReader _runtimeInputReader;
    
    public event Action rebindComplete;
    public event Action rebindCanceled;
    public event Action<InputAction, int> rebindStarted;

    public static RebindManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (inputReader != null)
        {
            _runtimeInputReader = Instantiate(inputReader);
            _runtimeInputReader.Init();
        }
        else
        {
            Debug.LogWarning("RebindManager: inputReader asset não atribuído.");
        }
    }

    
    public InputReader GetInputReader()
    {
        return _runtimeInputReader ?? inputReader;
    }
    
    public void StartRebind(InputAction action, int bindingIndex, TextMeshProUGUI statusText, bool excludeMouse)
    {
        if (action == null || action.bindings.Count <= bindingIndex)
        {
            Debug.Log("Couldn't find action or binding");
            return;
        }
        
        if (action.bindings[bindingIndex].isComposite)
        {
            int firstPartIndex = bindingIndex + 1;

            if (firstPartIndex < action.bindings.Count &&
                action.bindings[firstPartIndex].isPartOfComposite)
            {
                DoRebind(action, firstPartIndex, statusText, true, excludeMouse);
            }
            return;
        }
        
        DoRebind(action, bindingIndex, statusText, false, excludeMouse);
    }
    
    private void DoRebind(InputAction actionToRebind, int bindingIndex,
                          TextMeshProUGUI statusText, bool allCompositeParts,
                          bool excludeMouse)
    {
        if (actionToRebind == null || bindingIndex < 0)
            return;

        var binding = actionToRebind.bindings[bindingIndex];
        string bindingName = string.IsNullOrEmpty(binding.name) ? actionToRebind.name : binding.name;

        statusText.text = $"Press a key for: {bindingName}";

        actionToRebind.Disable();

        var rebind = actionToRebind.PerformInteractiveRebinding(bindingIndex);
        
        rebind.OnComplete(operation =>
        {
            actionToRebind.Enable();
            operation.Dispose();

            if (allCompositeParts)
            {
                int nextBindingIndex = bindingIndex + 1;
                
                if (nextBindingIndex < actionToRebind.bindings.Count &&
                    actionToRebind.bindings[nextBindingIndex].isPartOfComposite)
                {
                    DoRebind(actionToRebind, nextBindingIndex, statusText, true, excludeMouse);
                    return;
                }
            }

            SaveBindingOverride(actionToRebind);
            rebindComplete?.Invoke();
        });

        rebind.OnCancel(operation =>
        {
            actionToRebind.Enable();
            operation.Dispose();
            rebindCanceled?.Invoke();
        });

        if (excludeMouse)
            rebind.WithControlsExcluding("Mouse");

        rebindStarted?.Invoke(actionToRebind, bindingIndex);
        rebind.Start();
    }

    
    public string GetBindingName(InputAction action, int index)
    {
        return action.GetBindingDisplayString(index);
    }

    
    private void SaveBindingOverride(InputAction action)
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            PlayerPrefs.SetString(action.actionMap + action.name + i, action.bindings[i].overridePath);
        }
    }

    public void LoadBindingOverride(InputAction action)
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            string overridePath = PlayerPrefs.GetString(action.actionMap + action.name + i);

            if (!string.IsNullOrEmpty(overridePath))
                action.ApplyBindingOverride(i, overridePath);
        }
    }

    
    public void ResetBinding(InputAction action, int bindingIndex)
    {
        if (action == null || action.bindings.Count <= bindingIndex)
        {
            Debug.Log("Could not find action or binding");
            return;
        }
        
        if (action.bindings[bindingIndex].isComposite)
        {
            action.RemoveBindingOverride(bindingIndex);
            
            for (int i = bindingIndex + 1;
                 i < action.bindings.Count && action.bindings[i].isPartOfComposite;
                 i++)
            {
                action.RemoveBindingOverride(i);
            }

            SaveBindingOverride(action);
            return;
        }
        
        action.RemoveBindingOverride(bindingIndex);
        SaveBindingOverride(action);
    }

    
    public InputAction GetRuntimeAction(InputActionReference reference)
    {
        if (reference == null || reference.action == null) return null;
        var reader = GetInputReader();
        if (reader == null || reader.Controls == null) return reference.action;
        var asset = reader.Controls.asset;
        if (asset == null) return reference.action;
        return asset.FindAction(reference.action.id) ?? reference.action;
    }
}
