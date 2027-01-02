using System;
using System.Collections;
using UnityEngine;

public class FollowPoint : MonoBehaviour
{
    [SerializeField]
    private GameObject target;
    [SerializeField]
    private Transform targetRotation;

    public int turnId;
    private float laneProgress;
    private float laneComplete = -1;
    private Vector3 location;
    public LTDescr lTDescr;
    public bool player = false;
    private bool collectedBooster;
    public Action<LTDescr> hitAction;
    public Action<LTDescr> knockAction;
    public Action addBoosterAction;

    // Update is called once per frame
    private void LateUpdate()
    {
        if (lTDescr != null)
        {
            laneProgress = Mathf.Clamp01(lTDescr.passed / Mathf.Max(0.0001f, lTDescr.time));
            if (laneProgress == 0)
                laneComplete++;
        }

        transform.rotation = targetRotation.rotation;
        transform.position = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
    }

    public void ChangeLane(int dir)
    {
        location = target.transform.localPosition;

        Debug.Log(target.transform.localPosition.x);
        if (dir < 0) //left turn
        {
            location.x -= 12;

            if (location.x <= -12)
                location.x = -12;
        }
        else  //right turn
        {
            location.x += 12;

            if (location.x >= 12)
                location.x = 12;
        }

        turnId = LeanTween.moveLocalX(target, location.x, 1).id;
    }

    private void OnTriggerEnter(Collider collision)
    {
        FollowPoint target = collision.gameObject.GetComponent<FollowPoint>();

        if (target != null)
        {
            if (target.player)
            {
                if (hitAction != null)
                {
                    hitAction(lTDescr);
                }
            }
            else
            {
                if (knockAction != null)
                    knockAction(lTDescr);

                LeanTween.pause(turnId);
            }
        }


        if (collision.gameObject.name == "Booster")
        {
            if (player == true && collectedBooster == false)
            {
                StartCoroutine(CollectCooldown());

                if (addBoosterAction != null)
                    addBoosterAction();
            }
        }
    }

    private IEnumerator CollectCooldown()
    {
        collectedBooster = true;
        yield return new WaitForSeconds(2);
        collectedBooster = false;
    }
}
