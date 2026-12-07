using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class GroundDetector : MonoBehaviour
{
    [SerializeField] float _distance = 0;
    [SerializeField] int _rays = 1;
    [SerializeField] float _width = 1f;

    private LayerMask _groundMask;
    private SurfaceType _currentSurface;
    private bool _isGrounded = false;
    private int _lastCheckFrame = -1;

    private void Start()
    {
        _groundMask = LayerMask.GetMask("Ground");
    }

    private void Refresh()
    {
        if (_lastCheckFrame == Time.frameCount) return;
        _lastCheckFrame = Time.frameCount;

        _isGrounded = false;
        _currentSurface = SurfaceType.Invalid;

        float unit = _rays > 0 ? _width / _rays : 0f;
        for (int i = 0; i <= _rays; ++i)
        {
            Vector2 origin = new Vector2(transform.position.x - _width / 2 + unit * i, transform.position.y);
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, _distance, _groundMask);
            if (!hit) continue;

            _isGrounded = true;
            _currentSurface = SurfaceFromString(hit.collider.tag);
            return;
        }
    }

    public bool IsGrounded()
    {
        Refresh();
        return _isGrounded;
    }

    public SurfaceType GetGroundSurface()
    {
        Refresh();
        return _currentSurface;
    }

    private void OnDrawGizmos()
    {
        float unit = _width / _rays;
        for(int i = 0; i <= _rays; ++i) Debug.DrawRay(new Vector2(transform.position.x - (_width / 2) + unit * i, transform.position.y), Vector2.down * _distance, Color.red);
    }

    public static SurfaceType SurfaceFromString(string s)
    {
        switch(s)
        {
            case "Wooden": return SurfaceType.Wood;
            case "Metallic": return SurfaceType.Metal;
            case "Plastic": return SurfaceType.Plastic;
            case "Cardboard": return SurfaceType.Cardboard;
            case "Cloud": return SurfaceType.Cloud;
            case "Balloon" : return SurfaceType.Balloon;
            default: return SurfaceType.Invalid;
        }
    }
}

public enum SurfaceType
{
    Wood,
    Metal,
    Plastic,
    Cardboard,
    Invalid,
    Cloud,
    Balloon
}
