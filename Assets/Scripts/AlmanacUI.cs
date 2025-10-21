using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class AlmanacSceneUI : MonoBehaviour
{
    public GameObject almanacPanel;
    public GameObject pausePanel;
    public GameObject soundPanel;
    public GameObject CharacterDetail;

    public Button resumeButton;
    public Button soundButton;
    public Button mainMenuButton;
    public Button backButton;
    public Button closeDetailButton;
    public Button pauseButton; // Add this

    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    private void Start()
    {
        ShowAlmanac();
        SetupButtonListeners();
        ConnectCharacterButtons();
    }

    private void Update()
    {
        // Using new Input System
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    private void SetupButtonListeners()
    {
        // Pause button
        pauseButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            TogglePause();
        });

        // Pause menu buttons
        resumeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            TogglePause();
        });

        soundButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            ShowSoundPanel();
        });

        mainMenuButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            ReturnToMainMenu();
        });

        // Sound menu buttons
        backButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            ShowPausePanel();
        });

        // Character detail button
        closeDetailButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayButtonClick();
            CloseDetails();
        });

        // Volume sliders
        masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    private void ConnectCharacterButtons()
    {
        Button[] allButtons = FindObjectsOfType<Button>();

        foreach (Button button in allButtons)
        {
            if (button != pauseButton && button != resumeButton &&
                button != soundButton && button != mainMenuButton &&
                button != backButton && button != closeDetailButton)
            {
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance.PlayButtonClick();
                    ShowCharacterDetails();
                });
            }
        }
    }

    public void ShowCharacterDetails()
    {
        CharacterDetail.SetActive(true);
    }

    public void CloseDetails()
    {
        CharacterDetail.SetActive(false);
    }

    public void ShowAlmanac()
    {
        almanacPanel.SetActive(true);
        pausePanel.SetActive(false);
        soundPanel.SetActive(false);
        CharacterDetail.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowPausePanel()
    {
        pausePanel.SetActive(true);
        soundPanel.SetActive(false);
        almanacPanel.SetActive(false);
        CharacterDetail.SetActive(false);
        LoadSliderValues();
        Time.timeScale = 0f;
    }

    public void ShowSoundPanel()
    {
        soundPanel.SetActive(true);
        pausePanel.SetActive(false);
        almanacPanel.SetActive(false);
        CharacterDetail.SetActive(false);
        Time.timeScale = 0f;
    }

    public void TogglePause()
    {
        if (pausePanel.activeInHierarchy || soundPanel.activeInHierarchy)
        {
            ShowAlmanac();
        }
        else
        {
            ShowPausePanel();
        }
    }

    private void LoadSliderValues()
    {
        masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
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

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}