using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIStartMenu : MonoBehaviour
{
    public static UIStartMenu Instance { get; private set; }
    
    [Header("按钮引用")]
    public Button startButton;
    public Button settingsButton;
    public Button exitButton;
    
    [Header("设置面板（可选）")]
    public GameObject settingsPanel;
    public Button settingsBackButton;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void Start()
    {
        BindButtons();
    }
    
    private void BindButtons()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartGameClicked);
        }
        
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExitClicked);
        }
        
        if (settingsBackButton != null)
        {
            settingsBackButton.onClick.AddListener(OnSettingsBackClicked);
        }
    }
    
    private void OnStartGameClicked()
    {
        Debug.Log("开始游戏");
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        LoadGameScene();
    }
    
    private void OnSettingsClicked()
    {
        Debug.Log("打开设置");
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    private void OnSettingsBackClicked()
    {
        Debug.Log("关闭设置");
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    
    private void OnExitClicked()
    {
        Debug.Log("退出游戏");
        UnityEditor.EditorApplication.isPlaying = false;

        Application.Quit();
    }
    
    private void LoadGameScene()
    {
        SceneManager.LoadScene("MainGame");
    }
}