using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UISettingsPanel : MonoBehaviour
{
    
    [Header("音乐音量")]
    public Slider musicVolumeSlider;
    public TextMeshProUGUI musicVolumeText;
    
    [Header("亮度设置")]
    public Slider brightnessSlider;
    public TextMeshProUGUI brightnessText;
    
    [Header("返回按钮")]
    public Button backButton;
    
    private void Start()
    {
        
        DontDestroyOnLoad(gameObject);
        
        BindButtons();
        LoadSettings();
        UpdateUI();
    }
    
    private void BindButtons()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(OnBackClicked);
        }
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }
        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.AddListener(OnBrightnessChanged);
        }
    }
    
    private void LoadSettings()
    {
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        }
        if (brightnessSlider != null)
        {
            brightnessSlider.value = PlayerPrefs.GetFloat("Brightness", 1.0f);
        }
    }
    
    private void OnMusicVolumeChanged(float value)
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.SetMusicVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            PlayerPrefs.Save();
        }
        UpdateVolumeText(musicVolumeText, value);
    }
    
    private void OnBrightnessChanged(float value)
    {
        PlayerPrefs.SetFloat("Brightness", value);
        PlayerPrefs.Save();
        ApplyBrightness(value);
        UpdateBrightnessText(brightnessText, value);
    }
    
    private void ApplyBrightness(float brightness)
    {
        Canvas[] allCanvases = FindObjectsOfType<Canvas>();
    
        foreach (Canvas canvas in allCanvases)
        {
            if (canvas.isRootCanvas)
            {
            CanvasGroup canvasGroup = canvas.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = canvas.gameObject.AddComponent<CanvasGroup>();
            }
            
            canvasGroup.alpha = Mathf.Clamp(brightness, 0.5f, 2.0f);
            }
        }
    
    PlayerPrefs.SetFloat("Brightness", brightness);
    PlayerPrefs.Save();
    
    Debug.Log($"🔆 亮度已调整为: {Mathf.RoundToInt(brightness * 100)}%");
    }
    
    private void UpdateVolumeText(TextMeshProUGUI text, float value)
    {
        if (text != null)
        {
            text.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
    }
    
    private void UpdateBrightnessText(TextMeshProUGUI text, float value)
    {
        if (text != null)
        {
            text.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
    }
    
    private void UpdateUI()
    {
        if (musicVolumeText != null)
        {
            UpdateVolumeText(musicVolumeText, musicVolumeSlider.value);
        }
        
        if (brightnessText != null)
        {
            UpdateBrightnessText(brightnessText, brightnessSlider.value);
        }
    }
    
    private void OnBackClicked()
    {
        gameObject.SetActive(false);
    }
}