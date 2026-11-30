using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;
    [SerializeField] Volume postVolume;
    [SerializeField] Text label;
    [SerializeField] PlayerHealth player;

    void Start()
    {
        Refresh();
    }

    public void Toggle()
    {
        On = !On;
        if (!On)
        {
            ClearParticles();
            player.CancelFeedback(true);
        }
        Refresh();
    }

    public static void ClearParticles()
    {
        foreach (var effect in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void Refresh()
    {
        postVolume.enabled = On;
        label.text = On ? "effects: on" : "effects: off";
    }
}
