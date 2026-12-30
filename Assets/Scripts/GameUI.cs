using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text boosterText;

    public void DisplayBooster(int booster)
    {
        boosterText.text = "x" + booster;
    }
}
