using UnityEngine;

public class PortalController : MonoBehaviour
{
    public int requiresLocation = 0;
    public int targetLocation = 1;
    public float activationDistance = 3f;
    public Color inactiveColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
    public Color activeColor = new Color(0.2f, 1f, 0.5f, 0.8f);

    private bool _isActive = false;
    private Renderer _rend;
    private Light _pointLight;
    private bool _playerInRange = false;

    private void Start()
    {
        _rend = GetComponent<Renderer>();
        _pointLight = GetComponent<Light>();

        bool alreadyDefeated = LocationManager.Instance != null &&
            LocationManager.Instance.IsMinibossDefeated(requiresLocation);

        if (alreadyDefeated)
            SetActive(true);
        else
            SetActive(false);
    }

    private void Update()
    {
        if (!_isActive) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.transform.position);
        if (dist <= activationDistance)
        {
            if (!_playerInRange)
            {
                _playerInRange = true;
                Debug.Log("[Portal] Player in range");
                if (UIManager.Instance != null)
                    UIManager.Instance.ShowMessage("Press [E] to enter");
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("[Portal] E pressed");
                // TODO: Заменить заглушку на реальный звук
                if (AudioManager.Instance != null) AudioManager.Instance.PlayPortalSound();
                if (LocationManager.Instance != null)
                {
                    Debug.Log($"[Portal] Transition from location {requiresLocation} -> {targetLocation}");
                    LocationManager.Instance.AutoSaveOnLocationEnter();
                    LocationManager.Instance.GoToLocation(targetLocation);
                }
                else
                {
                    Debug.LogError("[Portal] LocationManager.Instance is null!");
                }
            }
        }
        else
        {
            if (_playerInRange)
            {
                _playerInRange = false;
                if (UIManager.Instance != null)
                    UIManager.Instance.HideMessage();
            }
        }
    }

    public void Activate()
    {
        Debug.Log($"[Portal] Activated at location {targetLocation}");
        SetActive(true);
    }

    private void SetActive(bool active)
    {
        _isActive = active;
        if (_rend != null)
        {
            Material mat = _rend.material;
            mat.color = active ? activeColor : inactiveColor;
            if (active)
                mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", active ? Color.green * 0.5f : Color.black);
        }
        if (_pointLight != null)
            _pointLight.enabled = active;
    }
}
