using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RebindMenu : MonoBehaviour
{
    [SerializeField] private InputActionReference inputActionReference;
    
    [Range(0, 20)]
    [SerializeField] private int selectedBinding;
    
    [SerializeField] private InputBinding.DisplayStringOptions displayStringOptions;
    
    [SerializeField] private InputBinding inputBinding;
    
    private int _bindingIndex;
    private string _actionName;
    
    [SerializeField] private TextMeshProUGUI actionText;
    [SerializeField] private TextMeshProUGUI rebindText;
    
    [SerializeField] private Button rebindButton;
    [SerializeField] private Button resetButton;


    private void OnEnable()
    {
        rebindButton.onClick.AddListener(() => Rebind());
        resetButton.onClick.AddListener(() => Reset());

        if (inputActionReference != null)
        {
            GetBindingInfo();
            UpdateUI();
        }
    }
    
    private void OnValidate()
    {
        if (inputActionReference != null)
        {
            GetBindingInfo();
            UpdateUI();
        }
    }
    
    private void GetBindingInfo()
    {
        if (inputActionReference.action != null)
            _actionName = inputActionReference.action.name;

        if(inputActionReference.action.bindings.Count > selectedBinding)
        {
            inputBinding = inputActionReference.action.bindings[selectedBinding];
            _bindingIndex = selectedBinding;
        }
    }
    
    private void UpdateUI()
    {
        if (actionText != null)
            actionText.text = _actionName;

        if (rebindText != null)
        {
            if (Application.isPlaying)
            {
                //grab info from Input manager
            }
            else
            {
                rebindText.text = inputActionReference.action.GetBindingDisplayString(_bindingIndex);
            }
        }
    }
    
    private void Rebind()
    {
        
    }
    
    private void Reset()
    {
        
    }
}
