using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class PlayerLook : MonoBehaviour
{
    [Header("Configuracao de interacao com a porta")]
    [SerializeField] private float interactDistance = 1f;
    [SerializeField] private LayerMask interactLayers = ~0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    [SerializeField] private GameObject promptUI;
    [SerializeField] private Text promptText;

    [Header("Configuracao de movimento da camera")]
    [SerializeField] private float mouseSensitivity = 200f;
    [SerializeField] private Transform playerBody;

    private DoorController currentDoor;
    private float xRotation;

    /// <summary>
    /// Define um corpo do jogador padrão a partir do transform pai quando ele não foi atribuído manualmente.
    /// </summary>
    private void Awake()
    {
        if (playerBody == null && transform.parent != null)
        {
            playerBody = transform.parent;
        }
    }

    /// <summary>
    /// Configura o cursor para o modo de jogo e oculta o prompt de interação no início da cena.
    /// </summary>
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SetPromptVisible(false);
    }

    /// <summary>
    /// Atualiza a rotação da câmera, detecta portas à frente e trata a interação do jogador.
    /// </summary>
    private void Update()
    {
        RotateCamera();
        DetectDoor();
        HandleDoorInteraction();
    }

    /// <summary>
    /// Aplica a rotação vertical da câmera e a rotação horizontal do corpo com base no movimento do mouse.
    /// </summary>
    private void RotateCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation = Mathf.Clamp(xRotation - mouseY, -80f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }

    /// <summary>
    /// Dispara um raycast à frente da câmera para identificar uma porta interagível e atualizar o prompt.
    /// </summary>
    private void DetectDoor()
    {
        DoorController detectedDoor = null;
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayers))
        {
            detectedDoor = hit.collider.GetComponentInParent<DoorController>();
        }

        currentDoor = detectedDoor;
        UpdatePromptState();
    }

    /// <summary>
    /// Executa a abertura ou o fechamento da porta atual quando a tecla de interação é pressionada.
    /// </summary>
    private void HandleDoorInteraction()
    {
        if (currentDoor == null || !Input.GetKeyDown(interactKey))
        {
            return;
        }

        currentDoor.ToggleDoor();
        UpdatePromptState();
    }

    /// <summary>
    /// Sincroniza a visibilidade e o texto do prompt com o estado da porta atualmente detectada.
    /// </summary>
    private void UpdatePromptState()
    {
        bool hasDoorInFront = currentDoor != null;

        SetPromptVisible(hasDoorInFront);

        if (!hasDoorInFront || promptText == null)
        {
            return;
        }

        promptText.text = currentDoor.IsOpen
            ? $"({interactKey}) fechar a porta"
            : $"({interactKey}) abrir a porta";
    }

    /// <summary>
    /// Exibe ou oculta a interface de prompt de interação, caso ela esteja configurada.
    /// </summary>
    /// <param name="shouldBeVisible">Indica se o prompt deve ficar visível.</param>
    private void SetPromptVisible(bool shouldBeVisible)
    {
        if (promptUI == null)
        {
            return;
        }

        promptUI.SetActive(shouldBeVisible);
    }
}
