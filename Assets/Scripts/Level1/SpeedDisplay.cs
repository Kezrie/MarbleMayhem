using UnityEngine;
using TMPro;

public class SpeedDisplay : MonoBehaviour
{
    [Tooltip("The marble's Rigidbody")]
    [SerializeField] private Rigidbody marbleRb;

    [Tooltip("The TMP text to show speed")]
    [SerializeField] private TMP_Text speedText;

    void Update()
    {
        if (marbleRb == null || speedText == null) return;

        float speed = marbleRb.linearVelocity.magnitude;

        speedText.text = $"{speed:0.00} m/s";
    }
}
