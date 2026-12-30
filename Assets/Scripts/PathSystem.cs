using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PathSystem : MonoBehaviour
{
    [SerializeField]
    private Transform pathContainer;

    private Vector3[] pathPoints;
    private LTBezierPath ltPath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Init()
    {
        pathPoints = new Vector3[pathContainer.childCount];

        for (int i = 0; i < pathContainer.childCount; i++)
        {
            pathPoints[i] = pathContainer.GetChild(i).position;
        }

        ltPath = new LTBezierPath(pathPoints);
    }


    public LTDescr StartPath(GameObject target, float totalDuration, int index = 0)
    {
        if (target == null)
            return null;

        Vector3[] points = ltPath.pts;

        for (int i = 0; i < index; i++)
        {
            points = points.TakeLast(4).Concat(points.SkipLast(4)).ToArray();
        }
        LTBezierPath newLtPath = new LTBezierPath(points);


        LTDescr newDescr = LeanTween.move(target, newLtPath, totalDuration).setOrientToPath(true).setEase(LeanTweenType.linear).setLoopCount(-1);


        return newDescr;
    }

    public void PausePath()
    {
        LeanTween.pauseAll();
    }

    public void ResumePath()
    {
        LeanTween.resumeAll();
    }

    public void StopPath()
    {
        LeanTween.cancelAll();
    }

    public void RetimeMove(LTDescr target, float newDuration)
    {
        if (target == null || !LeanTween.isTweening(target.id))
            return;

        // Keep progress proportional so it doesn't snap to completion early.
        float progress = Mathf.Clamp01(target.passed / Mathf.Max(0.0001f, target.time));
        target.time = Mathf.Max(0.0001f, newDuration);
        target.passed = progress * target.time;
    }


    #region Draw path
    private void OnDrawGizmos()
    {
        pathPoints = new Vector3[pathContainer.childCount];

        for (int i = 0; i < pathContainer.childCount; i++)
        {
            pathPoints[i] = pathContainer.GetChild(i).position;
        }

        LTBezierPath ltPath = new LTBezierPath(pathPoints);
        ltPath.gizmoDraw();

        Gizmos.color = Color.cyan;
    }
    #endregion
}
