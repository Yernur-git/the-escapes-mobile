using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    [SerializeField] AudioClip pickupSound;
    [SerializeField] ParticleSystem pickupFx;
    PrisonExit exit;
    bool collected;

    public void Configure(PrisonExit destination)
    {
        exit = destination;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.TryGetComponent<PlayerHealth>(out var player) || !player.IsAlive) return;
        if (!exit.Unlock()) return;
        collected = true;
        player.GetComponent<SfxPlayer>().Play(pickupSound, .55f, false);
        if (JuiceSwitch.On) Instantiate(pickupFx, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
