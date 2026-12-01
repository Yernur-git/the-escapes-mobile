using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] float flashTime = .08f;
    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    SpriteRenderer sr;
    MaterialPropertyBlock block;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        if (!JuiceSwitch.On) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        Set(1f);
        yield return new WaitForSeconds(flashTime);
        for (float a = 1f; a > 0f; a -= Time.deltaTime * 20f)
        {
            Set(a);
            yield return null;
        }
        Set(0f);
    }

    public void ResetFlash()
    {
        StopAllCoroutines();
        Set(0f);
    }

    void OnDisable() { ResetFlash(); }

    void Set(float value)
    {
        if (sr == null || block == null) return;
        sr.GetPropertyBlock(block);
        block.SetFloat(FlashId, value);
        sr.SetPropertyBlock(block);
    }
}
