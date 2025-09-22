using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class ScrollUV : MonoBehaviour
{
    [Tooltip("UV units per second")]
    public Vector2 speed;
    private RawImage img;
    private Rect uvRect;

    void Awake()
    {
        img    = GetComponent<RawImage>();
        uvRect = img.uvRect;
    }

    void Update()
    {
        uvRect.x += speed.x * Time.deltaTime;
        uvRect.y += speed.y * Time.deltaTime;
        img.uvRect = uvRect;
    }
}
