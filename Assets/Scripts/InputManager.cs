using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Система обработки ввода для игры White Destroyer
/// Поддерживает как старый Input Manager, так и новый Input System
/// </summary>
public class InputManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInput playerInput;

    [Header("Old Input Manager Settings")]
    [Tooltip("Если использовать старый Input Manager, установите это в true")]
    [SerializeField] private bool useLegacyInput = false;

    // События для подписки других скриптов
    public delegate void MovementEvent(Vector2 direction);
    public event MovementEvent OnMovement;

    public delegate void AttackEvent();
    public event AttackEvent OnAttack;

    public delegate void InteractEvent();
    public event InteractEvent OnInteract;

    public delegate void PauseEvent();
    public event PauseEvent OnPause;

    public delegate void MagicEvent(int spellIndex);
    public event MagicEvent OnMagicCast;

    public delegate void EscapeEvent();
    public event EscapeEvent OnEscape;

    private Vector2 movementInput;
    private bool attackPressed;
    private bool interactPressed;
    private bool pausePressed;
    private int magicIndex = -1;
    private bool escapePressed;

    private static InputManager instance;

    /// <summary>
    /// Singleton экземпляр InputManager
    /// </summary>
    public static InputManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindAnyObjectByType<InputManager>();
                if (instance == null)
                {
                    GameObject obj = new GameObject("InputManager");
                    instance = obj.AddComponent<InputManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // Инициализация PlayerInput
        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
        }

        if (playerInput != null)
        {
            playerInput.onActionTriggered += OnActionTriggered;
        }
    }

    private void OnDestroy()
    {
        if (playerInput != null)
        {
            playerInput.onActionTriggered -= OnActionTriggered;
        }
    }

    /// <summary>
    /// Обработка действий Input System
    /// </summary>
    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        var action = context.action;

        if (action.name == "Movement")
        {
            movementInput = context.ReadValue<Vector2>();
        }
        else if (action.name == "Attack")
        {
            if (context.performed)
            {
                attackPressed = true;
            }
        }
        else if (action.name == "Interact")
        {
            if (context.performed)
            {
                interactPressed = true;
            }
        }
        else if (action.name == "Pause")
        {
            if (context.performed)
            {
                pausePressed = true;
            }
        }
        else if (action.name.StartsWith("Magic"))
        {
            int index = int.Parse(action.name.Substring(5)) - 1;
            if (context.performed)
            {
                magicIndex = index;
            }
            else if (context.canceled)
            {
                magicIndex = -1;
            }
        }
        else if (action.name == "Escape")
        {
            if (context.performed)
            {
                escapePressed = true;
            }
        }
    }

    private void Update()
    {
        if (!useLegacyInput)
        {
            HandleNewInputSystem();
        }
        else
        {
            HandleLegacyInput();
        }
    }

    /// <summary>
    /// Обработка ввода через новый Input System
    /// </summary>
    private void HandleNewInputSystem()
    {
        // Движение
        if (OnMovement != null && movementInput != Vector2.zero)
        {
            OnMovement.Invoke(movementInput);
        }

        // Атака
        if (attackPressed && OnAttack != null)
        {
            OnAttack.Invoke();
            attackPressed = false;
        }

        // Взаимодействие
        if (interactPressed && OnInteract != null)
        {
            OnInteract.Invoke();
            interactPressed = false;
        }

        // Пауза
        if (pausePressed && OnPause != null)
        {
            OnPause.Invoke();
            pausePressed = false;
        }

        // Магия
        if (magicIndex >= 0 && magicIndex < 5 && OnMagicCast != null)
        {
            OnMagicCast.Invoke(magicIndex);
            magicIndex = -1;
        }

        // Побег
        if (escapePressed && OnEscape != null)
        {
            OnEscape.Invoke();
            escapePressed = false;
        }
    }

    /// <summary>
    /// Обработка ввода через старый Input Manager
    /// </summary>
    private void HandleLegacyInput()
    {
        // Движение
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector2 movement = new Vector2(horizontal, vertical).normalized;

        if (OnMovement != null && movement != Vector2.zero)
        {
            OnMovement.Invoke(movement);
        }

        // Атака
        if (Input.GetButtonDown("Fire1") && OnAttack != null)
        {
            OnAttack.Invoke();
        }

        // Взаимодействие
        if (Input.GetButtonDown("Interact") && OnInteract != null)
        {
            OnInteract.Invoke();
        }

        // Пауза
        if (Input.GetButtonDown("Cancel") && OnPause != null)
        {
            OnPause.Invoke();
        }

        // Магия (1-5)
        for (int i = 0; i < 5; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) && OnMagicCast != null)
            {
                OnMagicCast.Invoke(i);
            }
        }

        // Побег
        if (Input.GetButtonDown("Jump") && OnEscape != null)
        {
            OnEscape.Invoke();
        }
    }

    /// <summary>
    /// Включить/отключить Input System
    /// </summary>
    /// <param name="enable">true - включить, false - отключить</param>
    public void SetInputSystemEnabled(bool enable)
    {
        useLegacyInput = !enable;

        if (playerInput != null)
        {
            playerInput.enabled = enable;
        }
    }

    /// <summary>
    /// Проверить, включен ли Input System
    /// </summary>
    /// <returns>true - Input System включен</returns>
    public bool IsInputSystemEnabled()
    {
        return !useLegacyInput;
    }

    /// <summary>
    /// Получить текущее направление движения
    /// </summary>
    /// <returns>Вектор направления (нормализованный)</returns>
    public Vector2 GetMovementDirection()
    {
        return movementInput;
    }

    /// <summary>
    /// Сбросить все состояния ввода
    /// </summary>
    public void ResetInputStates()
    {
        movementInput = Vector2.zero;
        attackPressed = false;
        interactPressed = false;
        pausePressed = false;
        magicIndex = -1;
        escapePressed = false;
    }
}
