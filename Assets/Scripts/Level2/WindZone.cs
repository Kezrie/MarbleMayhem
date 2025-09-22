using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Collider))]
public class WindZone : MonoBehaviour
{
    [Header("Wind Settings")]
    [Tooltip("Base direction the wind blows in world-space")]
    public Vector3 baseDirection = Vector3.right;
    [Tooltip("Minimum wind speed (m/s)")]
    public float minStrength = 2f;
    [Tooltip("Maximum wind speed (m/s)")]
    public float maxStrength = 15f;
    [Tooltip("How often (sec) to pick a new random wind strength")]
    public float changeInterval = 3f;

    [Header("UI (assign in Inspector)")]
    public GameObject windMeterPanel;
    public TMP_Text speedText;
    public TMP_Text directionText;

    private Rigidbody _playerRb;
    private float _currentStrength;
    private float _timer;

    void Start()
    {
        PickNewWind();
        windMeterPanel.SetActive(false);
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= changeInterval)
        {
            PickNewWind();
            _timer = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerRb = other.attachedRigidbody;
        windMeterPanel.SetActive(true);
        UpdateUI();
    }

    void OnTriggerStay(Collider other)
    {
        if (_playerRb == null) return;
        Vector3 dir = baseDirection.normalized;
        _playerRb.AddForce(dir * _currentStrength * Time.fixedDeltaTime,
                           ForceMode.Acceleration);
        UpdateUI();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        windMeterPanel.SetActive(false);
        _playerRb = null;
    }

    private void PickNewWind()
    {
        _currentStrength = Random.Range(minStrength, maxStrength);
        float angleDeg = Random.Range(0f, 360f);
        float angleRad = angleDeg * Mathf.Deg2Rad;
        baseDirection = new Vector3(Mathf.Cos(angleRad), 0f, Mathf.Sin(angleRad));
    }

    private void UpdateUI()
    {
        speedText.text = $"{_currentStrength:0.0} m/s";

        Vector3 d = baseDirection.normalized;
        
        Vector3 camRight   = Camera.main.transform.right;
        Vector3 camForward = Camera.main.transform.forward;
        camRight.y = 0f;    camForward.y = 0f;
        camRight.Normalize();
        camForward.Normalize();

        float dotX = Vector3.Dot(d, camRight);
        float dotZ = Vector3.Dot(d, camForward);

        if (Mathf.Abs(dotX) > Mathf.Abs(dotZ))
            directionText.text = dotX > 0f ? ">" : "<";
        else
            directionText.text = dotZ > 0f ? "^" : "v";
    }
}
