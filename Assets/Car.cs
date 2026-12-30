using TMPro;
using UnityEngine;

public class Car : MonoBehaviour
{
    [System.Serializable]
    public struct WheelSlot
    {
        public WheelCollider collider;
        public Transform mesh;
        public bool steer;
        public bool motor;
    }

    public Camera camera;
    public Rigidbody rigidbody;
    public float minFOV = 60f;
    public float maxFOV = 85f;
    public float speedKMH;
    public float maxSpeedKMH = 100f;
    public TMP_Text text;
    
    public WheelSlot[] wheels;
    public float maxMotorTorque = 1500f;
    public float maxBrakeTorque = 3000f;
    public float maxSteerAngle = 30f;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            this.transform.position += new Vector3(0,10,0);
        }
    }

    void FixedUpdate()
    {
        float throttle = Input.GetAxis("Vertical");
        float steerInput = Input.GetAxis("Horizontal");
        bool braking = Input.GetKey(KeyCode.Space);

        float motor = throttle * maxMotorTorque;
        float steer = steerInput * maxSteerAngle;
        float brake = braking ? maxBrakeTorque : 0f;

        float speedMS = rigidbody.linearVelocity.magnitude;
        speedKMH = speedMS * 3.6f;

        foreach (var w in wheels)
        {
            if (w.steer)
                w.collider.steerAngle = steer;

            if (speedKMH < maxSpeedKMH)
            {
                w.collider.motorTorque = w.motor ? motor : 0f;
            }
            else
            {
                w.collider.motorTorque = 0f;
            }

            w.collider.brakeTorque = brake;

            w.collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            w.mesh.SetPositionAndRotation(pos, rot);
        }

        //text.text = Mathf.RoundToInt(speedKMH) + " km/h";

        float speedRatio = Mathf.Clamp01(speedKMH / maxSpeedKMH);
        camera.fieldOfView = Mathf.Lerp(minFOV, maxFOV, speedRatio);
    }
}
