using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string scneneToLoad;
    [SerializeField] private GameObject mainMenuObject;
    [SerializeField] private GameObject creditsMenuObject;
    [SerializeField] private GameObject optionsMenuObject;
    [SerializeField] private GameObject controlsMenuObject;
    [SerializeField] private GameObject gameModeMenuObject;

    public void Play()
    {
        mainMenuObject.SetActive(false);
        gameModeMenuObject.SetActive(true);
    }

    public void PlayFullHealth()
    {
        FighterHealth.SetGameMode(FighterHealth.GameMode.FullHealth);
        SceneManager.LoadScene(scneneToLoad);
    }

    public void PlayHitBased()
    {
        FighterHealth.SetGameMode(FighterHealth.GameMode.HitBased);
        SceneManager.LoadScene(scneneToLoad);
    }

    public void Credits()
    {
        mainMenuObject.SetActive(false);
        creditsMenuObject.SetActive(true);
    }

    public void Options()
    {
        mainMenuObject.SetActive(false);
        optionsMenuObject.SetActive(true);
    }

    public void Controls()
    {
        mainMenuObject.SetActive(false);
        controlsMenuObject.SetActive(true);
    }

    public void Back()
    {
        creditsMenuObject.SetActive(false);
        if (optionsMenuObject != null)
        {
            optionsMenuObject.SetActive(false);
        }
        if (controlsMenuObject != null)
        {
            controlsMenuObject.SetActive(false);
        }
        if (gameModeMenuObject != null)
        {
            gameModeMenuObject.SetActive(false);
        }
        mainMenuObject.SetActive(true);
    }

    public void Quit()
    {
        Debug.Log("Quit");
        Application.Quit();
    }

}
