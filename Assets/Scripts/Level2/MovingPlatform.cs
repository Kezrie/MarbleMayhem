using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Waypoints")]
    [Tooltip("Drag your two child points here")]
    public Transform PointA;
    public Transform PointB;

    [Header("Motion Settings")]
    [Tooltip("Units per second")]
    public float speed = 3f;
    [Tooltip("Pause (seconds) at each end")]
    public float dwellTime = 0.5f;

    private Vector3 _start, _end;
    private float _journeyLength;
    private float _t;            
    private int   _direction = 1; 
    private float _dwellTimer;

    void Start()
    {
        _start = PointA.position;
        _end   = PointB.position;
        _journeyLength = Vector3.Distance(_start, _end);
        _t = 0f;
    }

    void Update()
    {
        if (_dwellTimer > 0f)
        {
            _dwellTimer -= Time.deltaTime;
            return;
        }

        _t += _direction * (speed / _journeyLength) * Time.deltaTime;
        if (_t >= 1f)
        {
            _t = 1f;
            _direction = -1;
            _dwellTimer = dwellTime;
        }
        else if (_t <= 0f)
        {
            _t = 0f;
            _direction = 1;
            _dwellTimer = dwellTime;
        }

        Vector3 newPos = Vector3.Lerp(_start, _end, _t);
        transform.position = newPos;
    }
}
