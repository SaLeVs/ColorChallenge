using System;
using System.Collections;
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
          
          StartCoroutine(RegrabCursor());
      }

      private void InputReader_OnOptionsEvent(bool isActive)
      {
          _isMenuActive = !optionsMenuUI.activeSelf;
          optionsMenuUI.SetActive(_isMenuActive);
          SetCursorState(_isMenuActive);
      }

      private void SetCursorState(bool menuActive)
      {
          if (menuActive)
          {
              Cursor.visible = true;
              Cursor.lockState = CursorLockMode.None;
          }
          else
          {
              Cursor.visible = false;
              StartCoroutine(RegrabCursor());
          }
      }

      private IEnumerator RegrabCursor()
      {
          Cursor.lockState = CursorLockMode.None;
          yield return null; 
          
          Cursor.lockState = CursorLockMode.Locked;
          Cursor.visible = false;
      }

      private void OnDisable()
      {
          if (inputReader != null)
              inputReader.OnOptionsEvent -= InputReader_OnOptionsEvent;
          
          StartCoroutine(RegrabCursor());
      }
}
