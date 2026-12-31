using UnityEngine;

public class StrafeTilt : CameraEffect
{ 
    [SerializeField] float degreesPerUnit = 0.4f;
    [SerializeField] float sharpness = 8f;
    float rotationAngle;

    public override void Tick(float dt)
    {
        // Player velocity to flat & local space
        Vector3 flatVelocity = player.InverseTransformDirection(Vector3.ProjectOnPlane(velocity, Vector3.up));

        float multiplier = Vector3.Angle(flatVelocity, new(input.move.x, 0, input.move.y)) / 180;
        float target = -flatVelocity.magnitude * degreesPerUnit * multiplier;

        // frame-rate independent smoothing
        rotationAngle = Mathf.Lerp(rotationAngle, target, 1f - Mathf.Exp(-sharpness * dt));
        RotationOffset = Quaternion.LookRotation(flatVelocity) * new Vector3(target, 0, 0);
    }
}
