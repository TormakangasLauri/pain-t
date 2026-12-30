using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    CameraEffect[] effects;
    Vector3 basePosition;
    Quaternion baseRotation;

    void Awake()
    {
        effects = GetComponents<CameraEffect>();
        basePosition = transform.localPosition;
        baseRotation = transform.localRotation;
    }

    void LateUpdate() // runs after movement in Update
    {
        Vector3 position = basePosition;
        Vector3 rotation = Vector3.zero;

        foreach (var effect in effects)
        {
            if (!effect.enabled) continue;
            effect.Tick(Time.deltaTime);
            position += effect.PositionOffset;
            rotation += effect.RotationOffset;
        }

        transform.localPosition = position;
        transform.localRotation = baseRotation * Quaternion.Euler(rotation);
    }
}
