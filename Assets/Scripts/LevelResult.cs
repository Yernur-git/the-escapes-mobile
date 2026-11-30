using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelResult : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Text title;
    [SerializeField] Button pauseButton;
    [SerializeField] SaveManager saveManager;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] LevelLoader loader;
    [SerializeField] SfxPlayer sounds;
    [SerializeField] AudioClip win, lose;
    [SerializeField] ParticleSystem winFx, captureFx;

    public bool IsFinished { get; private set; }

    public void Finish(bool escaped)
    {
        if (IsFinished) return;
        IsFinished = true;
        sounds.Play(escaped ? win : lose, .7f, false);
        if (escaped) saveManager.LevelCompleted(GameSession.levelIndex, playerHealth.CurrentHealth, loader.LevelCount);
        title.text = escaped ? "you escaped" : "caught";
        pauseButton.interactable = false;
        playerHealth.CancelFeedback(false);
        JuiceSwitch.ClearParticles();
        Time.timeScale = 0f;
        if (JuiceSwitch.On)
            Instantiate(escaped ? winFx : captureFx, playerHealth.transform.position, Quaternion.identity);
        StartCoroutine(ShowResult());
    }

    IEnumerator ShowResult()
    {
        yield return new WaitForSecondsRealtime(.35f);
        panel.SetActive(true);
    }
}
