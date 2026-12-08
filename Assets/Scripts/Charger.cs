using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[RequireComponent(typeof(Rigidbody2D))]
public class Charger : MonoBehaviour
{
    enum State { Idle, WindUp, Dash, Stunned }

    [SerializeField] Transform player;
    [SerializeField] LayerMask obstacleMask;
    [SerializeField] LineRenderer warningLane;
    [SerializeField] Transform visual;
    [SerializeField] TextMesh stateLabel;
    [SerializeField] SpriteRenderer uniform;
    [SerializeField] ChargerStats stats;
    [SerializeField] SfxPlayer sounds;
    [SerializeField] AudioClip windUpSound, attackSound;
    [SerializeField] ParticleSystem attackFx;

    State state;
    Rigidbody2D rb;
    Collider2D hitbox;
    PlayerHealth playerHealth;
    Camera viewCamera;
    ContactFilter2D walls;
    readonly RaycastHit2D[] hits = new RaycastHit2D[1];
    Vector2 home, dashDirection;
    float timer, sightTimer, attackTimer, travelled;
    bool seesPlayer;
    Color normalColor;

    public void Configure(Transform target)
    {
        player = target;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<Collider2D>();
        playerHealth = player.GetComponent<PlayerHealth>();
        viewCamera = Camera.main;
        home = rb.position;
        normalColor = uniform.color;
        walls.SetLayerMask(obstacleMask);
        walls.useTriggers = false;
        stateLabel.gameObject.SetActive(PlayerPrefs.GetInt("guardLabels", 0) == 1);
        SetState(State.Idle);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.zero;
        if (!playerHealth.IsAlive) return;
        timer += Time.fixedDeltaTime;
        attackTimer -= Time.fixedDeltaTime;
        sightTimer -= Time.fixedDeltaTime;
        if (sightTimer <= 0f)
        {
            seesPlayer = CanSeePlayer();
            sightTimer = stats.sightInterval;
        }

        switch (state)
        {
            case State.Idle:
                if (Vector2.Distance(rb.position, home) > stats.homeTolerance)
                {
                    Face(home);
                    rb.MovePosition(Vector2.MoveTowards(rb.position, home,
                        stats.returnSpeed * Time.fixedDeltaTime));
                }
                else if (timer >= stats.idleDelay && attackTimer <= 0f && seesPlayer && OnScreen(.15f))
                    SetState(State.WindUp);
                break;
            case State.WindUp:
                if (!OnScreen(.15f)) SetState(State.Stunned);
                else
                {
                    Face(player.position);
                    DrawWarning();
                    if (timer >= stats.windUp)
                    {
                        if (OnScreen() && CanSeePlayer()) SetState(State.Dash);
                        else SetState(State.Stunned);
                    }
                }
                break;
            case State.Dash:
                float distance = Mathf.Min(stats.dashSpeed * Time.fixedDeltaTime, stats.dashLength - travelled);
                if (!OnScreen() || distance <= 0f ||
                    hitbox.Cast(dashDirection, walls, hits, distance + stats.collisionSkin) > 0)
                    SetState(State.Stunned);
                else
                {
                    rb.MovePosition(rb.position + dashDirection * distance);
                    travelled += distance;
                }
                break;
            case State.Stunned:
                if (timer >= stats.stunTime) SetState(State.Idle);
                break;
        }
    }

    void Face(Vector2 target)
    {
        Vector2 direction = target - rb.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.SetRotation(Mathf.MoveTowardsAngle(rb.rotation, angle, stats.turnSpeed * Time.fixedDeltaTime));
    }

    bool CanSeePlayer()
    {
        Vector2 toPlayer = (Vector2)player.position - rb.position;
        if (toPlayer.magnitude > stats.triggerRange) return false;
        return Physics2D.Raycast(rb.position, toPlayer.normalized,
            toPlayer.magnitude, obstacleMask).collider == null;
    }

    bool OnScreen(float margin = 0f)
    {
        Vector3 p = viewCamera.WorldToViewportPoint(rb.position);
        return p.z > 0f && p.x > -margin && p.x < 1f + margin &&
            p.y > -margin && p.y < 1f + margin;
    }

    Vector2 Facing()
    {
        return Quaternion.Euler(0, 0, rb.rotation) * Vector2.right;
    }

    void DrawWarning()
    {
        Vector2 direction = Facing();
        RaycastHit2D wall = Physics2D.Raycast(rb.position, direction, stats.dashLength, obstacleMask);
        warningLane.SetPosition(0, rb.position);
        warningLane.SetPosition(1, wall.collider != null ? wall.point : rb.position + direction * stats.dashLength);
    }

    void OnCollisionEnter2D(Collision2D collision) { Hit(collision); }
    void OnCollisionStay2D(Collision2D collision) { Hit(collision); }

    void Hit(Collision2D collision)
    {
        if (state != State.Dash || !OnScreen()) return;
        PlayerHealth target = collision.collider.GetComponent<PlayerHealth>();
        if (target != null) target.TakeDamage(stats.damage);
        SetState(State.Stunned);
    }

    void SetState(State next)
    {
        state = next;
        timer = 0f;
        warningLane.enabled = next == State.WindUp;
        RefreshStateLabel();
        uniform.color = next == State.Stunned ? normalColor * Color.gray : normalColor;
        if (next == State.WindUp)
        {
            DrawWarning();
            sounds.Play(windUpSound, .7f, false);
        }
        if (next == State.Dash)
        {
            dashDirection = Facing();
            travelled = 0f;
            sounds.Play(attackSound, .6f);
            if (JuiceSwitch.On)
                Instantiate(attackFx, transform.position, Quaternion.identity);
        }
        if (next == State.Stunned) attackTimer = stats.cooldown;
    }

    void LateUpdate()
    {
        visual.rotation = Quaternion.identity;
    }
    void RefreshStateLabel()
    {
        stateLabel.text = GameText.Get("guard_" + state.ToString().ToLowerInvariant());
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= LocaleChanged;
    }

    void LocaleChanged(Locale locale)
    {
        RefreshStateLabel();
    }
}
