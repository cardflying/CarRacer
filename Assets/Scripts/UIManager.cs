using System;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameUI gameUI;

    public Action<int> updateBoosterAction;

    public void Init()
    {
        updateBoosterAction = gameUI.DisplayBooster;
    }
}
