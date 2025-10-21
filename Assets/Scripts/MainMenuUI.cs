using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject SoundMenu;
    public Button NewGame;
    public Button Sounds;
    public Button Quit;
    public Button BackButton;
    public Slider MastVol;
    public Slider MusVol;
    public Slider SVol;

    private void Start()
    {
        ShowMainPanel();
        LoadSliderValues();
        SetupButtonListeners();
    }

    private void SetupButtonListeners()
    {
        NewGame.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            StartNewGame();
        });

        Sounds.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            ShowSoundPanel();
        });

        Quit.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            QuitGame();
        });

        BackButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            ShowMainPanel();
        });

        MastVol.onValueChanged.AddListener(OnMasterVolumeChanged);
        MusVol.onValueChanged.AddListener(OnMusicVolumeChanged);
        SVol.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    public void ShowMainPanel()
    {
        MainMenu.SetActive(true);
        SoundMenu.SetActive(false);
    }

    public void ShowSoundPanel()
    {
        MainMenu.SetActive(false);
        SoundMenu.SetActive(true);
    }

    private void LoadSliderValues()
    {
        MastVol.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        MusVol.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        SVol.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    public void OnMasterVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMasterVolume(value);
    }

    public void OnMusicVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);
    }

    public void OnSFXVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
    }

    public void StartNewGame()
    {
        SceneManager.LoadScene("Almanac"); 
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}