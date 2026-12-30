using UnityEngine;

public class Car2 : MonoBehaviour
{
    public float speed;
    public float turn;
    public float boost;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Booster();
        }

        float throttle = Input.GetAxis("Vertical") * speed;
        float steerInput = Input.GetAxis("Horizontal");


        Vector3 currentSpeed = new Vector3(0,0, 1 * Time.deltaTime * throttle + boost) ;
        Debug.Log(currentSpeed);
        transform.localEulerAngles += Vector3.up * steerInput * turn;
        transform.Translate(currentSpeed , Space.Self);
    }

    private void Booster()
    {
        boost = 0.4f;
        LeanTween.value(0.4f, 0, 3).setOnUpdate((float x) =>
        {
            boost = x;
        });
    }
}
