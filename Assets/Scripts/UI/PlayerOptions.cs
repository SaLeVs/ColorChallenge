using System;
using UnityEngine;

public class PlayerOptions : MonoBehaviour
{
      [SerializeField] private InputReader inputReader;
      [SerializeField] private GameObject optionsMenuUI;
      
      private bool _isMenuActive;
      private void Start()
      {
          inputReader.OnOptionsEvent += InputReader_OnOptionsEvent;
          
          optionsMenuUI.SetActive(false);
          SetCursorState(false);
      }

      private void InputReader_OnOptionsEvent(bool isActive)
      {
          _isMenuActive = !optionsMenuUI.activeSelf;
          
          optionsMenuUI.SetActive(_isMenuActive);
          SetCursorState(_isMenuActive);
      }
      
      private void SetCursorState(bool menuActive)
      {
          Cursor.visible = menuActive;
          Cursor.lockState = menuActive ? CursorLockMode.None : CursorLockMode.Locked;
      }
    
      private void OnDisable()
      {
          inputReader.OnOptionsEvent -= InputReader_OnOptionsEvent;
          SetCursorState(false);
      }
}
