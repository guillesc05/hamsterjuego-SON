using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MovementComponent : MonoBehaviour
{
    #region properties
    public UnityEvent StartedMoving;

    [SerializeField]
    private float _strength = 200.0f;
    [SerializeField]
    private float _airStrength = 100.0f;

    [SerializeField]
    private float _maxSpeed = 400.0f;

    [SerializeField]
    private float _threshold = 1.0f;

    private Vector2 _moveDir = Vector2.zero;

    private Rigidbody2D _rb;
    private Transform _transform;
    private SpriteRenderer _renderer;
    private GroundDetector _groundDetector;
    private ConstantForce2D _constantForce;

    private bool _isSticking = false;

    private float _startMovingEventCooldown = 1.0f;
    private float _countDown = 1.0f;

    #endregion

    #region methods
    public void SetDirection(Vector2 dir)
    {
        _moveDir = dir;
    }

    public void RightKeyReleased()
    {
        if (_moveDir.x == 1.0)
            _moveDir.x = 0;
    }
    public void LeftKeyReleased()
    {
        if (_moveDir.x == -1.0)
            _moveDir.x = 0;
    }

    public bool IsMoving()
    {
        return _rb.linearVelocity.magnitude > _threshold;
    }
    #endregion


    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();   
        _transform = GetComponent<Transform>();
        _renderer = GetComponent<SpriteRenderer>();
        _groundDetector = GetComponent<GroundDetector>();
        _constantForce = GetComponent<ConstantForce2D>();
    }

    void FixedUpdate()
    {
        if(_moveDir.x != 0)
        {
            // Yap
            if(!IsMoving() && _countDown < 0)
            {
                StartedMoving.Invoke();
                _countDown = _startMovingEventCooldown;
            }

            Vector2 forceDir = _constantForce.force.normalized;
            (forceDir.x, forceDir.y) = (forceDir.y, forceDir.x);

            forceDir.y *= -1;

            forceDir = new Vector2(Mathf.Abs(forceDir.x), Mathf.Abs(forceDir.y));

            Vector2 forcePosition = new Vector2(_transform.position.x, _transform.position.y + _renderer.size.y / 4);
            //if(forceDir != Vector2.zero || _isSticking) 
            if(_groundDetector.IsGrounded() || _isSticking)
                _rb.AddForceAtPosition(_moveDir.x * forceDir * _strength, forcePosition);
            else _rb.AddForceAtPosition(_moveDir.x * forceDir * _airStrength, forcePosition);

            _rb.linearVelocity = new Vector2(Mathf.Clamp(_rb.linearVelocity.x, -_maxSpeed, _maxSpeed), _rb.linearVelocity.y); 
        }
    }

    public float getSpeed()
    {
        return _rb.linearVelocity.magnitude;
    }

    void Update() => _countDown -= Time.deltaTime;

    public void SetSticking(bool s) => _isSticking = s; 
}
