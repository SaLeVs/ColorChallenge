using System;
using System.Collections;
using UnityEngine;

public class PlayerOptions : MonoBehaviour
{ 
      [SerializeField] private GameObject optionsMenuUI;
      
      private bool _isMenuActive;
      private InputReader inputReader;

      private void Start()
      {
          inputReader = RebindManager.Instance.GetInputReader();
          inputReader.OnOptionsEvent += InputReader_OnOptionsEvent;
      }

      private void InputReader_OnOptionsEvent()
      {
          _isMenuActive = !_isMenuActive;
          optionsMenuUI.SetActive(_isMenuActive);

          if (_isMenuActive)
          {
              Cursor.lockState = CursorLockMode.None;
              Cursor.visible = true;
          }
          else
          {
              Cursor.lockState = CursorLockMode.Locked;
              Cursor.visible = false;
          }
      }

      public void CloseMenu()
      {
          InputReader_OnOptionsEvent();
      }
      
      private void OnDisable()
      {
          if (inputReader != null)
              inputReader.OnOptionsEvent -= InputReader_OnOptionsEvent;
      }
}
