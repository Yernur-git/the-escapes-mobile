using UnityEngine;
using UnityEngine.UI;

public class PrisonExit : MonoBehaviour
{
    [SerializeField] LevelResult result;
    [SerializeField] TextMesh marker;
    [SerializeField] SpriteRenderer sign;
    Text objective;
    string levelName;

    public bool HasKey { get; private set; }

    public void Configure(string title, Text label)
    {
        levelName = title;
        objective = label;
        HasKey = false;
        Refresh();
    }

    public bool Unlock()
    {
        if (HasKey || result.IsFinished) return false;
        HasKey = true;
        Refresh();
        return true;
    }

    void Refresh()
    {
        objective.text = levelName + (HasKey ? " - key 1/1 - reach exit" : " - key 0/1 - find key");
        marker.text = HasKey ? "exit" : "locked";
        sign.color = HasKey ? new Color(.2f,.48f,.3f) : new Color(.55f,.25f,.19f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (HasKey && player != null && player.IsAlive) result.Finish(true);
    }
}
