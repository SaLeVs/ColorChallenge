using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button onlineButton;
    [SerializeField] private Button lanButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button creditsButton;
    
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject onlineMenu;
    [SerializeField] private GameObject lanMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject creditsMenu;


    public void Awake()
    {
        onlineMenu.SetActive(false);
        lanMenu.SetActive(false);
        optionsMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }
    
    public void ShowOnlineMenu()
    {
        mainMenu.SetActive(false);
        onlineMenu.SetActive(true);
    }
    
    public void ShowLanMenu()
    {
        mainMenu.SetActive(false);
        lanMenu.SetActive(true);
    }
    
    public void ShowOptionsMenu()
    {
        mainMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }
    
    public void ShowCreditsMenu()
    {
        mainMenu.SetActive(false);
        creditsMenu.SetActive(true);
    }
    
    
}
