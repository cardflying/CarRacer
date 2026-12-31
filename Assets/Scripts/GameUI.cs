using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text boosterText;

    [SerializeField]
    private GameObject playMenu;
    [SerializeField]
    private GameObject startMenu;
    [SerializeField]
    private Button playButton;
    [SerializeField]
    private GameObject pauseMenu;
    [SerializeField]
    private Button pauseButton;
    [SerializeField]
    private Button resumeButton;
    [SerializeField]
    private Button exitButton;
    [SerializeField]
    private TMP_Text prepareText;

    public UnityAction playAction;
    public UnityAction pauseAction;
    public UnityAction resumeAction;
    public UnityAction exitAction;


    public void Init()
    {
        playButton.onClick.AddListener(() => {
            playAction();
            StartMenu(false);
            PlayMenu(true);
        });
        pauseButton.onClick.AddListener(() =>
        {
            PauseMenu(true);
            PlayMenu(false);
            pauseAction();
        });
        resumeButton.onClick.AddListener(() =>
        {
            PauseMenu(false);
            PlayMenu(true);
            resumeAction();
        });
        exitButton.onClick.AddListener(() =>
        {
            PauseMenu(false);
            exitAction();
        });

        StartMenu(true);
        PauseMenu(false);
        PlayMenu(false);
    }

    public void Close()
    {
        playButton.onClick.RemoveAllListeners();
        pauseButton.onClick.RemoveAllListeners();
        exitButton.onClick.RemoveAllListeners();
    }

    public void DisplayBooster(int booster)
    {
        boosterText.text = "x" + booster;
    }

    public void StartMenu(bool show)
    {
        startMenu.SetActive(show);
    }

    public void PlayMenu(bool show)
    {
        playMenu.SetActive(show);
    }

    public void PauseMenu(bool show)
    {
        pauseMenu.SetActive(show);
    }

    public void PrepareDisplay(string prepapre)
    {
        prepareText.text = prepapre;
    }
}
