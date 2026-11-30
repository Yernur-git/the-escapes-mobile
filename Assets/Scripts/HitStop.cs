using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    bool frozen;

    public void Freeze(float seconds = .05f)
    {
        if (!JuiceSwitch.On || frozen || Time.timeScale == 0f) return;
        StartCoroutine(FreezeRoutine(seconds));
    }

    IEnumerator FreezeRoutine(float seconds)
    {
        frozen = true;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1f;
        frozen = false;
    }

    public void Cancel(bool resume)
    {
        StopAllCoroutines();
        if (frozen && resume) Time.timeScale = 1f;
        frozen = false;
    }

    void OnDisable() { Cancel(true); }
}
