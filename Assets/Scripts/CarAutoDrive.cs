using UnityEngine;

[DisallowMultipleComponent]
public class CarAutoPark : MonoBehaviour
{
    [Header("Pontos do trajeto")]
    [SerializeField] private Transform approachPoint;
    [SerializeField] private Transform parkingPoint;

    [Header("Velocidade alvo")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float parkSpeed = 2f;

    [Header("Suavizacao")]
    [SerializeField] private float acceleration = 2f;
    [SerializeField] private float rotationSpeed = 2f;

    [Header("Distancias")]
    [SerializeField] private float reachDistance = 0.5f;
    [SerializeField] private float stopDistance = 0.3f;
    [SerializeField] private float finalAlignAngle = 1f;

    [Header("Controle")]
    [SerializeField] private bool autoStart = true;

    private enum CarState
    {
        Idle,
        GoingToApproach,
        RotatingToParkingDirection,
        DrivingIntoParking,
        FinalAlignToInitialY,
        Parked
    }

    private CarState state = CarState.Idle;
    private float currentSpeed;
    private float initialYRotation;

    /// <summary>
    /// Armazena a rotação inicial do carro e inicia o estacionamento automático quando configurado.
    /// </summary>
    private void Start()
    {
        CacheInitialRotation();

        if (autoStart)
        {
            StartParking();
        }
    }

    /// <summary>
    /// Atualiza a máquina de estados responsável pelo deslocamento automático do carro.
    /// </summary>
    private void Update()
    {
        switch (state)
        {
            case CarState.GoingToApproach:
                GoToApproachPoint();
                break;

            case CarState.RotatingToParkingDirection:
                RotateToParkingDirection();
                break;

            case CarState.DrivingIntoParking:
                DriveIntoParking();
                break;

            case CarState.FinalAlignToInitialY:
                FinalAlignToInitialY();
                break;
        }
    }

    /// <summary>
    /// Move o carro até o ponto de aproximação e ajusta sua rotação para a direção de deslocamento.
    /// </summary>
    private void GoToApproachPoint()
    {
        if (approachPoint == null)
        {
            return;
        }

        Vector3 targetPosition = GetPlanarTargetPosition(approachPoint);
        Vector3 toTarget = targetPosition - transform.position;

        if (toTarget.magnitude <= reachDistance)
        {
            TransitionTo(CarState.RotatingToParkingDirection);
            return;
        }

        Vector3 direction = toTarget.normalized;

        AccelerateTowards(moveSpeed);
        transform.position += direction * currentSpeed * Time.deltaTime;
        RotateTowards(direction);
    }

    /// <summary>
    /// Gira o carro para alinhar sua frente com a direção da vaga antes de entrar nela.
    /// </summary>
    private void RotateToParkingDirection()
    {
        if (parkingPoint == null)
        {
            return;
        }

        Vector3 direction = GetPlanarDirectionTo(parkingPoint.position);

        if (direction == Vector3.zero)
        {
            TransitionTo(CarState.FinalAlignToInitialY);
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) < 2f)
        {
            TransitionTo(CarState.DrivingIntoParking);
        }
    }

    /// <summary>
    /// Avança o carro em linha reta até a posição final de estacionamento.
    /// </summary>
    private void DriveIntoParking()
    {
        if (parkingPoint == null)
        {
            return;
        }

        Vector3 targetPosition = GetPlanarTargetPosition(parkingPoint);

        if (Vector3.Distance(transform.position, targetPosition) <= stopDistance)
        {
            TransitionTo(CarState.FinalAlignToInitialY);
            return;
        }

        AccelerateTowards(parkSpeed);

        Vector3 forward = GetPlanarForward();

        if (forward == Vector3.zero)
        {
            return;
        }

        transform.position += forward * currentSpeed * Time.deltaTime;
    }

    /// <summary>
    /// Corrige a rotação final do carro para coincidir com a orientação inicial registrada.
    /// </summary>
    private void FinalAlignToInitialY()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, initialYRotation, 0f);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);

        if (Quaternion.Angle(transform.rotation, targetRotation) >= finalAlignAngle)
        {
            return;
        }

        transform.rotation = targetRotation;
        TransitionTo(CarState.Parked);
    }

    /// <summary>
    /// Reinicia o fluxo de estacionamento automático quando os pontos necessários estão configurados.
    /// </summary>
    public void StartParking()
    {
        if (!HasValidPath())
        {
            return;
        }

        CacheInitialRotation();
        TransitionTo(CarState.GoingToApproach);
    }

    /// <summary>
    /// Verifica se o carro possui os dois pontos de navegação exigidos pelo fluxo de estacionamento.
    /// </summary>
    /// <returns>
    /// <c>true</c> quando os pontos de aproximação e estacionamento estão definidos; caso contrário, <c>false</c>.
    /// </returns>
    private bool HasValidPath()
    {
        return approachPoint != null && parkingPoint != null;
    }

    /// <summary>
    /// Registra a rotação Y atual para ser usada no alinhamento final do carro.
    /// </summary>
    private void CacheInitialRotation()
    {
        initialYRotation = transform.eulerAngles.y;
    }

    /// <summary>
    /// Troca o estado atual do carro e zera a velocidade acumulada para a próxima etapa.
    /// </summary>
    /// <param name="nextState">Novo estado da máquina de estacionamento.</param>
    private void TransitionTo(CarState nextState)
    {
        currentSpeed = 0f;
        state = nextState;
    }

    /// <summary>
    /// Aproxima suavemente a velocidade atual da velocidade alvo configurada para a etapa corrente.
    /// </summary>
    /// <param name="targetSpeed">Velocidade desejada para o estado atual.</param>
    private void AccelerateTowards(float targetSpeed)
    {
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
    }

    /// <summary>
    /// Retorna a posição do alvo projetada no mesmo plano Y do carro.
    /// </summary>
    /// <param name="target">Transform de referência do alvo.</param>
    /// <returns>Posição do alvo ajustada para o plano do carro.</returns>
    private Vector3 GetPlanarTargetPosition(Transform target)
    {
        return new Vector3(target.position.x, transform.position.y, target.position.z);
    }

    /// <summary>
    /// Calcula uma direção horizontal normalizada até uma posição no mundo.
    /// </summary>
    /// <param name="worldPosition">Posição de destino em coordenadas globais.</param>
    /// <returns>Direção no plano XZ ou <see cref="Vector3.zero"/> quando a distância é desprezível.</returns>
    private Vector3 GetPlanarDirectionTo(Vector3 worldPosition)
    {
        Vector3 direction = worldPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.0001f)
        {
            return Vector3.zero;
        }

        return direction.normalized;
    }

    /// <summary>
    /// Obtém o vetor frontal do carro projetado no plano horizontal.
    /// </summary>
    /// <returns>Direção frontal normalizada ou <see cref="Vector3.zero"/> quando inválida.</returns>
    private Vector3 GetPlanarForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude <= 0.0001f)
        {
            return Vector3.zero;
        }

        return forward.normalized;
    }

    /// <summary>
    /// Gira suavemente o carro para a direção informada.
    /// </summary>
    /// <param name="direction">Direção horizontal desejada para orientar o carro.</param>
    private void RotateTowards(Vector3 direction)
    {
        if (direction.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotationSpeed * Time.deltaTime);
    }
}
