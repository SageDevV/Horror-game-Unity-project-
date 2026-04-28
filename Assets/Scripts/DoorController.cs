using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class DoorController : MonoBehaviour
{
    [Header("Angulos (local Z ou Y)")]
    [SerializeField] private bool useAxisZ = true;
    [SerializeField] private float closedAngle = 0f;
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float speed = 90f;

    [Header("Audio")]
    [SerializeField] private AudioClip doorOpenAudio;
    [SerializeField] private AudioClip doorClosedAudio;
    [SerializeField] private AudioSource doorBehaviourAudioSource;
    [SerializeField] private float soundDelay = 0.75f;

    [SerializeField] private bool isOpen;

    public bool IsOpen => isOpen;

    private bool isMoving;
    private Coroutine delayedCloseSoundRoutine;

    /// <summary>
    /// Garante que a porta tenha uma fonte de áudio válida, mesmo quando ela não foi ligada pelo Inspector.
    /// </summary>
    private void Awake()
    {
        if (doorBehaviourAudioSource == null)
        {
            doorBehaviourAudioSource = GetComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Interrompe qualquer áudio de fechamento pendente quando o objeto é desativado.
    /// </summary>
    private void OnDisable()
    {
        StopDelayedCloseSound();
    }

    /// <summary>
    /// Move a rotação local da porta até o ângulo alvo enquanto ela estiver em transição.
    /// </summary>
    private void Update()
    {
        if (!isMoving)
        {
            return;
        }

        float targetAngle = isOpen ? openAngle : closedAngle;
        Vector3 localEulerAngles = transform.localEulerAngles;
        float currentAngle = useAxisZ ? localEulerAngles.z : localEulerAngles.y;
        float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, speed * Time.deltaTime);

        if (useAxisZ)
        {
            localEulerAngles.z = nextAngle;
        }
        else
        {
            localEulerAngles.y = nextAngle;
        }

        transform.localEulerAngles = localEulerAngles;

        if (Mathf.Abs(Mathf.DeltaAngle(nextAngle, targetAngle)) >= 0.1f)
        {
            return;
        }

        if (useAxisZ)
        {
            localEulerAngles.z = targetAngle;
        }
        else
        {
            localEulerAngles.y = targetAngle;
        }

        transform.localEulerAngles = localEulerAngles;
        isMoving = false;
    }

    /// <summary>
    /// Alterna o estado lógico da porta entre aberta e fechada e inicia a animação correspondente.
    /// </summary>
    public void ToggleDoor()
    {
        isOpen = !isOpen;
        isMoving = true;

        PlayToggleSound();
    }

    /// <summary>
    /// Escolhe e reproduz o áudio adequado para abertura ou fechamento da porta.
    /// </summary>
    private void PlayToggleSound()
    {
        StopDelayedCloseSound();

        if (isOpen)
        {
            PlayClip(doorOpenAudio);
            return;
        }

        if (soundDelay <= 0f)
        {
            PlayClip(doorClosedAudio);
            return;
        }

        delayedCloseSoundRoutine = StartCoroutine(PlayDoorSoundWithDelay());
    }

    /// <summary>
    /// Aguarda o tempo configurado antes de reproduzir o som de fechamento da porta.
    /// </summary>
    /// <returns>Coroutine responsável pelo atraso do áudio.</returns>
    private IEnumerator PlayDoorSoundWithDelay()
    {
        yield return new WaitForSeconds(Mathf.Max(0f, soundDelay));

        PlayClip(doorClosedAudio);
        delayedCloseSoundRoutine = null;
    }

    /// <summary>
    /// Reproduz um clipe de áudio único quando há clipe e fonte configurados.
    /// </summary>
    /// <param name="clip">Clipe que deve ser reproduzido.</param>
    private void PlayClip(AudioClip clip)
    {
        if (clip == null || doorBehaviourAudioSource == null)
        {
            return;
        }

        doorBehaviourAudioSource.PlayOneShot(clip);
    }

    /// <summary>
    /// Cancela a coroutine responsável pelo som atrasado de fechamento, se ela estiver ativa.
    /// </summary>
    private void StopDelayedCloseSound()
    {
        if (delayedCloseSoundRoutine == null)
        {
            return;
        }

        StopCoroutine(delayedCloseSoundRoutine);
        delayedCloseSoundRoutine = null;
    }
}
