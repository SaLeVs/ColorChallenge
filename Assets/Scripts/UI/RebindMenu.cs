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
        [SerializeField] private bool _excludeMouse;
        
        [SerializeField] private Button rebindButton;
        [SerializeField] private Button resetButton;
        
        private InputAction _runtimeAction;
        

        private void OnEnable()
        {
            rebindButton.onClick.AddListener(() => DoRebind());
            resetButton.onClick.AddListener(() => ResetBinding());

            if(inputActionReference != null)
            {
                _runtimeAction = RebindManager.Instance.GetRuntimeAction(inputActionReference);
                RebindManager.Instance.LoadBindingOverride(_runtimeAction ?? inputActionReference.action);
                
                GetBindingInfo();
                UpdateUI();
            }

            RebindManager.Instance.rebindComplete += UpdateUI;
            RebindManager.Instance.rebindCanceled += UpdateUI;
        }

        private void OnDisable()
        {
            RebindManager.Instance.rebindComplete -= UpdateUI;
            RebindManager.Instance.rebindCanceled -= UpdateUI;
        }

        private void OnValidate()
        {
            if (inputActionReference == null)
                return; 

            GetBindingInfo();
            UpdateUI();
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
                if (!Application.isPlaying)
                {
                    if (inputActionReference != null && inputActionReference.action != null)
                    {
                        rebindText.text = inputActionReference.action.GetBindingDisplayString(_bindingIndex);
                    }
                    return;
                }
                
                if (_runtimeAction != null)
                    rebindText.text = _runtimeAction.GetBindingDisplayString(_bindingIndex);
            }
        }

        private void DoRebind()
        {
            RebindManager.Instance.StartRebind(_runtimeAction, _bindingIndex, rebindText, _excludeMouse);
        }

        private void ResetBinding()
        {
            RebindManager.Instance.ResetBinding(inputActionReference.action, _bindingIndex);
            UpdateUI();
        }
    }
