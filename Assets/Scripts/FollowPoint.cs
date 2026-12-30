using System;
using UnityEngine;

public class FollowPoint : MonoBehaviour
{
    [SerializeField]
    private GameObject target;
    [SerializeField]
    private Transform targetRotation;

    public LTDescr lTDescr;
    public bool player = false;
    public Action<LTDescr> hitAction;
    public Action addBoosterAction;

    // Update is called once per frame
    private void LateUpdate()
    {
        transform.rotation = targetRotation.rotation;
        transform.position = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
    }

    public void ChangeLane(int dir)
    {
        if (dir < 0)
        {
            if (target.transform.localPosition.x > -12)
                LeanTween.moveLocalX(target, target.transform.localPosition.x  - 12, 1);
        }
        else
        {
            if (target.transform.localPosition.x < 12)
                LeanTween.moveLocalX(target, target.transform.localPosition.x + 12, 1);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        FollowPoint target = collision.gameObject.GetComponent<FollowPoint>();

        if (target != null && target.player == true)
        {
            if (hitAction != null)
            {
                hitAction(lTDescr);
            }
        }


        if (collision.gameObject.name == "Booster")
        {
            if (player == true)
            {
                if (addBoosterAction != null)
                    addBoosterAction();
            }
        }
    }
}
