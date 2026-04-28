using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator), typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private const string StandToSitStateName = "Stand to sit";
    private const string SittingStateName = "Sitting";
    private const string SitToStandStateName = "Sit to stand";

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int IsSittingHash = Animator.StringToHash("IsSitting");

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;

    [Header("Input")]
    [SerializeField] private KeyCode sitDownKey = KeyCode.E;
    [SerializeField] private KeyCode standUpKey = KeyCode.R;
    [SerializeField] private KeyCode runKey = KeyCode.LeftShift;

    private Animator anim;
    private CharacterController controller;

    /// <summary>
    /// Obtém e armazena as referências dos componentes necessários para movimentação e animação.
    /// </summary>
    private void Awake()
    {
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// Processa entradas de postura e executa a movimentação do personagem quando ela não está bloqueada.
    /// </summary>
    private void Update()
    {
        HandlePostureInput();

        if (IsMovementBlocked())
        {
            StopMovement();
            return;
        }

        MoveCharacter();
    }

    /// <summary>
    /// Lê as teclas responsáveis por sentar e levantar o personagem.
    /// </summary>
    private void HandlePostureInput()
    {
        if (Input.GetKeyDown(sitDownKey))
        {
            StandToSit();
        }

        if (Input.GetKeyDown(standUpKey))
        {
            SitToStand();
        }
    }

    /// <summary>
    /// Verifica se o personagem está em um estado de animação que impede a movimentação.
    /// </summary>
    /// <returns>
    /// <c>true</c> quando o personagem está sentado ou em transição de postura; caso contrário, <c>false</c>.
    /// </returns>
    private bool IsMovementBlocked()
    {
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);

        return anim.GetBool(IsSittingHash)
            || state.IsName(StandToSitStateName)
            || state.IsName(SittingStateName)
            || state.IsName(SitToStandStateName);
    }

    /// <summary>
    /// Interrompe o deslocamento do personagem e força os parâmetros de animação para estado parado.
    /// </summary>
    private void StopMovement()
    {
        controller.SimpleMove(Vector3.zero);
        anim.SetFloat(SpeedHash, 0f);
        anim.SetBool(IsRunningHash, false);
    }

    /// <summary>
    /// Lê o input de movimento, calcula a direção no mundo e atualiza deslocamento e animações.
    /// </summary>
    private void MoveCharacter()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 inputDirection = new Vector3(horizontalInput, 0f, verticalInput);
        float inputAmount = Mathf.Clamp01(inputDirection.magnitude);
        bool isRunning = inputAmount > 0f && Input.GetKey(runKey);

        Vector3 worldMoveDirection = transform.right * inputDirection.x + transform.forward * inputDirection.z;
        worldMoveDirection.y = 0f;

        if (worldMoveDirection.sqrMagnitude > 0.001f)
        {
            worldMoveDirection.Normalize();
        }

        float currentMoveSpeed = isRunning ? runSpeed : walkSpeed;

        controller.SimpleMove(worldMoveDirection * currentMoveSpeed);
        anim.SetFloat(SpeedHash, inputAmount);
        anim.SetBool(IsRunningHash, isRunning);
    }

    /// <summary>
    /// Ativa o parâmetro de animação que inicia a transição de ficar em pé para sentado.
    /// </summary>
    private void StandToSit()
    {
        if (anim.GetBool(IsSittingHash))
        {
            return;
        }

        anim.SetBool(IsSittingHash, true);
    }

    /// <summary>
    /// Desativa o parâmetro de animação que retorna o personagem do estado sentado para em pé.
    /// </summary>
    private void SitToStand()
    {
        if (!anim.GetBool(IsSittingHash))
        {
            return;
        }

        anim.SetBool(IsSittingHash, false);
    }
}
