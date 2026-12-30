using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private PathSystem pathSystem;

    [SerializeField]
    private GameObject leftLine;
    [SerializeField]
    private GameObject midLine;
    [SerializeField]
    private GameObject rightLine;
    [SerializeField]
    private GameObject left1Line;
    [SerializeField]
    private GameObject mid1Line;
    [SerializeField]
    private GameObject right1Line;
    [SerializeField]
    private FollowPoint playerCar;
    [SerializeField]
    private FollowPoint[] otherCar;

    [SerializeField]
    private Control control;
    [SerializeField]
    private ParticleSystem boostEffect;
    [SerializeField]
    private GameObject StartPoint;
    [SerializeField]
    private Material traficLightMaterial;

    [SerializeField]
    private UIManager uiManager;

    private float totalDuration = 30;
    private float randDuration;
    private int boostAmount;
    private int carIndex;
    private bool readjust = true;
    private bool boostUsed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (control != null)
        {
            control.moveAction = playerCar.ChangeLane;
            control.boostAction = ()=> { StartCoroutine(InitBoostSpeed()); };

            control.pauseAction = PauseGame;
            control.resumeAction = ResumeGame;
        }

        playerCar.addBoosterAction = AddBooster;

        foreach (var item in otherCar)
        {
            item.hitAction += SlowSpeed;
        }

        pathSystem.Init();

        uiManager.Init();
        ResetGame();
        //pathSystem.StartPath(car4);
        StartCoroutine(StartGame());
    }

    public void ResetGame()
    {
        totalDuration = 30;
        boostAmount = 0;
        carIndex = 0;
        boostUsed = false;

        traficLightMaterial.color = Color.red;
        StartPoint.SetActive(true);

        foreach (var item in otherCar)
        {
            item.hitAction += SlowSpeed;
        }

        pathSystem.StopPath();

        uiManager.updateBoosterAction(boostAmount);
    }

    public void PauseGame()
    {
        pathSystem.PausePath();
    }
    public void ResumeGame()
    {
        pathSystem.ResumePath();
    }

    private IEnumerator StartGame()
    {
        yield return StartCoroutine(TrafficLightStart());
        StartCoroutine(HideStartPoint());

        otherCar[0].lTDescr = pathSystem.StartPath(leftLine, totalDuration, 1);
        otherCar[1].lTDescr = pathSystem.StartPath(midLine, totalDuration, 1);
        otherCar[2].lTDescr = pathSystem.StartPath(rightLine, totalDuration, 1);
        playerCar.lTDescr = pathSystem.StartPath(mid1Line, totalDuration, 2);

        yield return StartCoroutine(ReadjustSpeed());
    }

    private IEnumerator HideStartPoint()
    {
        yield return new WaitForSeconds(10);

        StartPoint.SetActive(false);
    }


    private IEnumerator ReadjustSpeed()
    {
        while (readjust)
        {
            carIndex = carIndex % otherCar.Length;

            yield return new WaitForSeconds(2);

            randDuration = Random.Range(20, 25);

            pathSystem.RetimeMove(otherCar[carIndex].lTDescr, randDuration);

            carIndex++;
        }
    }

    private IEnumerator InitBoostSpeed()
    {
        if (boostAmount > 0 && boostUsed == false)
        {
            boostUsed = true;
            boostEffect.Play();
            boostAmount--;
            uiManager.updateBoosterAction(boostAmount);
            pathSystem.RetimeMove(playerCar.lTDescr, 19);
            yield return new WaitForSeconds(5);
            pathSystem.RetimeMove(playerCar.lTDescr, 30);
            boostEffect.Stop();
            boostUsed = false;
        }
        yield return null;
    }

    private void AddBooster()
    {
        boostAmount++;
        uiManager.updateBoosterAction(boostAmount);
    }

    private void SlowSpeed(LTDescr lTDescr)
    {
        pathSystem.RetimeMove(lTDescr, 40);
    }

    private IEnumerator TrafficLightStart()
    {
        yield return new WaitForSeconds(1);
        traficLightMaterial.color = Color.red;
        yield return new WaitForSeconds(1);
        traficLightMaterial.color = Color.yellow;
        yield return new WaitForSeconds(1);
        traficLightMaterial.color = Color.green;
    }
}
