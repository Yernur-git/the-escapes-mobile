using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 home;

    void Awake() { home = transform.localPosition; }

    public void Shake(float time = .2f, float strength = .06f)
    {
        if (!JuiceSwitch.On) return;
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(time, strength));
    }

    IEnumerator ShakeRoutine(float time, float strength)
    {
        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            if (Time.deltaTime > 0f)
            {
                float k = 1f - t / time;
                transform.localPosition = home + (Vector3)Random.insideUnitCircle * strength * k * k;
            }
            yield return null;
        }
        transform.localPosition = home;
    }

    public void ResetShake()
    {
        StopAllCoroutines();
        transform.localPosition = home;
    }

    void OnDisable() { ResetShake(); }
}
