using UnityEngine;

public class AntiRollBar : MonoBehaviour
{
    public WheelCollider wheelLeft;
    public WheelCollider wheelRight;
    public float antiRollForce = 5000f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        WheelHit hit;
        float travelL = 1.0f;
        float travelR = 1.0f;

        bool groundedL = wheelLeft.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-wheelLeft.transform.InverseTransformPoint(hit.point).y - wheelLeft.radius) / wheelLeft.suspensionDistance;

        bool groundedR = wheelRight.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-wheelRight.transform.InverseTransformPoint(hit.point).y - wheelRight.radius) / wheelRight.suspensionDistance;

        float antiRoll = (travelL - travelR) * antiRollForce;

        if (groundedL)
            rb.AddForceAtPosition(wheelLeft.transform.up * -antiRoll, wheelLeft.transform.position);

        if (groundedR)
            rb.AddForceAtPosition(wheelRight.transform.up * antiRoll, wheelRight.transform.position);
    }
}
