using System;
using UnityEngine;

public class Control : MonoBehaviour
{
    public Action<int> moveAction;
    public Action boostAction;
    public Action pauseAction;
    public Action resumeAction;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (moveAction != null)
                moveAction(-1);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (moveAction != null)
                moveAction(1);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (boostAction != null)
                boostAction();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (pauseAction != null)
                pauseAction();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (resumeAction != null)
                resumeAction();
        }
    }
}
