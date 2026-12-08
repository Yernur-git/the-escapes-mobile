using UnityEngine;
using UnityEngine.UI;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] Text label;
    float timer;
    int frames;

    void Awake()
    {
        Application.targetFrameRate = 60;
    }

    void Start()
    {
        label.text = GameText.Get("fps", 0);
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;
        if (timer < .5f) return;
        label.text = GameText.Get("fps", Mathf.RoundToInt(frames / timer));
        frames = 0;
        timer = 0f;
    }
}
