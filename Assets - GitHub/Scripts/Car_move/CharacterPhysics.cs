using UnityEngine;

public class CharacterPhysics : MonoBehaviour
{
    public Rigidbody carRb;
    public Rigidbody characterRb;

    public float leanForce = 8f;
    public float uprightForce = 5f;

    void FixedUpdate()
    {
        
        Vector3 targetUp = carRb.transform.up;

        Vector3 torque =
            Vector3.Cross(characterRb.transform.up, targetUp);

        characterRb.AddTorque(
            torque * uprightForce,
            ForceMode.Acceleration
        );

        float carAngularVelocity = carRb.angularVelocity.x;

        characterRb.AddTorque(
            Vector3.right * -carAngularVelocity * leanForce,
            ForceMode.Acceleration
        );
        
    }
}
