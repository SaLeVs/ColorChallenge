using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject onlineMenu;
    [SerializeField] private GameObject lanMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject creditsMenu;
    [SerializeField] private GameObject menuButton;
    
    [SerializeField] private GameObject optionsButton;


    public void Awake()
    {
        onlineMenu.SetActive(false);
        lanMenu.SetActive(false);
        optionsMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainMenu.SetActive(true);
        menuButton.SetActive(false);
    }
    
    public void ShowOnlineMenu()
    {
        mainMenu.SetActive(false);
        onlineMenu.SetActive(true);
        menuButton.SetActive(true);
    }
    
    public void ShowLanMenu()
    {
        mainMenu.SetActive(false);
        lanMenu.SetActive(true);
        menuButton.SetActive(true);
    }
    
    public void ShowOptionsMenu()
    {
        optionsMenu.SetActive(true);
        optionsButton.SetActive(false);
    }
    
    public void HideOptionsMenu()
    {
        optionsButton.SetActive(true);
        optionsMenu.SetActive(false);   
    }
    
    public void ShowCreditsMenu()
    {
        mainMenu.SetActive(false);
        creditsMenu.SetActive(true);
        menuButton.SetActive(true);
    }
    
    public void BackToMainMenu()
    {
        onlineMenu.SetActive(false);
        lanMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainMenu.SetActive(true);
        menuButton.SetActive(false);
    }
    
}
