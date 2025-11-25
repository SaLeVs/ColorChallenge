using System;
using System.Collections;
using UnityEngine;

public class PlayerOptions : MonoBehaviour
{
      [SerializeField] private InputReader inputReader;
      [SerializeField] private GameObject optionsMenuUI;
      
      private bool _isMenuActive = false;
      
      private void Start()
      {
          inputReader.OnOptionsEvent += InputReader_OnOptionsEvent;
      }

      private void InputReader_OnOptionsEvent(bool isActive)
      {
          _isMenuActive = !_isMenuActive;
          SetCursorState(_isMenuActive);
          optionsMenuUI.SetActive(_isMenuActive);
      }

      private void SetCursorState(bool menuActive)
      {
          Cursor.lockState = menuActive ? CursorLockMode.None : CursorLockMode.Locked;
          Cursor.visible = menuActive;
      }
      

      private void OnDisable()
      {
          if (inputReader != null)
              inputReader.OnOptionsEvent -= InputReader_OnOptionsEvent;
      }
}
