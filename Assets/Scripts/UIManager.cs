using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameUI gameUI;

    public Action<int> updateBoosterAction;
    public Action<bool> gameMenuAction;
    public Action<bool> pauseMenuAction;
    public Action<string> prepareAction;

    public void Init()
    {
        gameUI.Init();

        updateBoosterAction = gameUI.DisplayBooster;
        gameMenuAction = gameUI.StartMenu;
        pauseMenuAction = gameUI.PauseMenu;
        prepareAction = gameUI.PrepareDisplay;
    }

    public void Close()
    {
        gameUI.Close();

        updateBoosterAction = null;
        gameMenuAction = null;
        pauseMenuAction = null;
    }
}
