using UnityEngine;

public class SpriteDirectionController : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Camera _mainCamera;
    private int _lastDirection;

    [Header("Sprites")]
    public Sprite spriteFront;
    public Sprite spriteBack;
    public Sprite spriteSide;

    public const int DIR_FRONT = 0;
    public const int DIR_BACK = 1;
    public const int DIR_SIDE = 2;

    private void Start()
    {
        if (_spriteRenderer != null && spriteFront != null)
            _spriteRenderer.sprite = spriteFront;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer == null)
            _spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        _mainCamera = Camera.main;
    }

    public void SetDirection(Vector3 moveDirection)
    {
        if (_mainCamera == null) _mainCamera = Camera.main;
        if (_mainCamera == null) return;

        Vector3 cameraForward = _mainCamera.transform.forward;
        cameraForward.y = 0f;
        cameraForward.Normalize();

        float angle = Vector3.SignedAngle(cameraForward, moveDirection.normalized, Vector3.up);
        ApplyDirection(angle);
    }

    public void SetDirection(Vector3 moveDirection, Vector3 cameraForward, Vector3 cameraRight)
    {
        Vector3 dir = moveDirection.normalized;
        if (dir == Vector3.zero) return;

        float dotFwd = Vector3.Dot(dir, cameraForward);
        float dotRight = Vector3.Dot(dir, cameraRight);

        if (Mathf.Abs(dotFwd) > Mathf.Abs(dotRight))
            ApplyDirection(dotFwd > 0f ? 180f : 0f);
        else
            ApplyDirection(dotRight > 0f ? 90f : -90f);
    }

    public void ApplyLastDirection()
    {
        if (_animator == null) return;
        if (_animator.GetInteger("Direction") != _lastDirection)
        {
            _animator.SetInteger("Direction", _lastDirection);
            RestartAnimation();
        }
    }

    public void UpdateDirection(Vector3 playerPosition)
    {
        ApplyDirection(0f);
    }

    public void UpdateIdleDirection(Vector3 worldPosition)
    {
        if (_mainCamera == null) _mainCamera = Camera.main;
        if (_mainCamera == null) return;

        Vector3 fromPlayer = worldPosition - _mainCamera.transform.position;
        fromPlayer.y = 0f;
        if (fromPlayer.sqrMagnitude < 0.001f) return;
        fromPlayer.Normalize();

        float angle = Vector3.SignedAngle(fromPlayer, Vector3.forward, Vector3.up);
        ApplyDirection(angle);
    }

    public void RestartAnimation()
    {
        if (_animator == null || _animator.runtimeAnimatorController == null) return;
        float speed = _animator.GetFloat("Speed");
        int direction = _animator.GetInteger("Direction");
        string stateName = BuildStateName(speed, direction);
        _animator.Play(stateName, 0, 0f);
    }

    private string BuildStateName(float speed, int direction)
    {
        string speedPrefix;
        if (speed < 0.25f)
            speedPrefix = "Idle";
        else if (speed < 0.75f)
            speedPrefix = "Walk";
        else
            speedPrefix = "Run";

        string dirSuffix;
        switch (direction)
        {
            case DIR_FRONT: dirSuffix = "Front"; break;
            case DIR_BACK:  dirSuffix = "Back";  break;
            case DIR_SIDE:  dirSuffix = "Side";  break;
            default:        dirSuffix = "Front"; break;
        }

        if (speedPrefix == "Walk" && direction == DIR_BACK)
            speedPrefix = "Run";

        return speedPrefix + "_" + dirSuffix;
    }

    private void ApplyDirection(float angle)
    {
        if (_animator == null) return;

        bool changed = false;
        if (angle > -45f && angle <= 45f)
        {
            if (_animator.GetInteger("Direction") != DIR_FRONT) changed = true;
            _animator.SetInteger("Direction", DIR_FRONT);
            _spriteRenderer.flipX = false;
            if (spriteFront != null) _spriteRenderer.sprite = spriteFront;
            _lastDirection = DIR_FRONT;
        }
        else if (angle > 45f && angle <= 135f)
        {
            if (_animator.GetInteger("Direction") != DIR_SIDE) changed = true;
            _animator.SetInteger("Direction", DIR_SIDE);
            _spriteRenderer.flipX = true;
            if (spriteSide != null) _spriteRenderer.sprite = spriteSide;
            _lastDirection = DIR_SIDE;
        }
        else if (angle > -135f && angle <= -45f)
        {
            if (_animator.GetInteger("Direction") != DIR_SIDE) changed = true;
            _animator.SetInteger("Direction", DIR_SIDE);
            _spriteRenderer.flipX = false;
            if (spriteSide != null) _spriteRenderer.sprite = spriteSide;
            _lastDirection = DIR_SIDE;
        }
        else
        {
            if (_animator.GetInteger("Direction") != DIR_BACK) changed = true;
            _animator.SetInteger("Direction", DIR_BACK);
            _spriteRenderer.flipX = false;
            if (spriteBack != null) _spriteRenderer.sprite = spriteBack;
            _lastDirection = DIR_BACK;
        }

        if (changed) RestartAnimation();
    }
}
