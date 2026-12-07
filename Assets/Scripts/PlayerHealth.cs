using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] Image[] hearts;
    [SerializeField] LevelResult result;
    [SerializeField] SfxPlayer sounds;
    [SerializeField] AudioClip[] hits;
    [SerializeField] AudioClip death;
    [SerializeField] ParticleSystem hitFx;
    [SerializeField] CameraShake shake;
    [SerializeField] HitStop hitStop;

    int health;
    float hurtTimer;
    SpriteRenderer[] sprites;
    Color[] colors;
    HitFlash[] flashes;

    public bool IsAlive => health > 0;
    public int CurrentHealth => health;

    void Awake()
    {
        health = stats.maxHealth;
        sprites = GetComponentsInChildren<SpriteRenderer>();
        flashes = GetComponentsInChildren<HitFlash>();
        colors = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) colors[i] = sprites[i].color;
        RefreshHearts();
    }

    void Update()
    {
        hurtTimer = Mathf.Max(0f, hurtTimer - Time.deltaTime);
        for (int i = 0; i < sprites.Length; i++)
            sprites[i].color = hurtTimer > 0f ? colors[i] * new Color(1f, .55f, .55f) : colors[i];
    }

    public void TakeDamage(int damage)
    {
        if (!IsAlive || hurtTimer > 0f || result.IsFinished) return;
        health = Mathf.Max(0, health - damage);
        hurtTimer = stats.invulnerability;
        RefreshHearts();
        if (IsAlive)
        {
            sounds.PlayRandom(hits, .7f);
            if (JuiceSwitch.On)
            {
                Instantiate(hitFx, transform.position, Quaternion.identity);
                foreach (var flash in flashes) flash.Flash();
                shake.Shake();
                hitStop.Freeze();
            }
        }
        else
        {
            sounds.Play(death, .65f, false);
            result.Finish(false);
        }
    }

    public void CancelFeedback(bool resume)
    {
        hitStop.Cancel(resume);
        shake.ResetShake();
        foreach (var flash in flashes) flash.ResetFlash();
    }

    public void Revive(Vector2 position)
    {
        health = 1;
        hurtTimer = Mathf.Max(2f, stats.invulnerability);
        var body = GetComponent<Rigidbody2D>();
        body.position = position;
        body.linearVelocity = Vector2.zero;
        transform.position = position;
        RefreshHearts();
    }

    void RefreshHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].color = i < health ? Color.white : new Color(1f, 1f, 1f, .2f);
    }
}
