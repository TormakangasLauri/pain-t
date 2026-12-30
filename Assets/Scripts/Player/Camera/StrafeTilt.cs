using UnityEngine;

public class StrafeTilt : CameraEffect
{ 
    [SerializeField] float degreesPerSpeed = 0.4f;
    [SerializeField] float sharpness = 8f;
    float roll;

    public override void Tick(float dt)
    {
        Vector3 moveDirection = velocity != Vector3.zero ? velocity : Vector3.forward;
        float sideSpeed = player.InverseTransformDirection(velocity).x;
        float target = -sideSpeed * degreesPerSpeed;

        // frame-rate independent smoothing
        roll = Mathf.Lerp(roll, target, 1f - Mathf.Exp(-sharpness * dt));
        RotationOffset = Quaternion.LookRotation(moveDirection, Vector3.up) * new Vector3(0f, 0f, roll);
    }
}
