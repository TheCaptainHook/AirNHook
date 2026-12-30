using Mirror;
using UnityEngine;

public class SpikeBall : InhalableObject
{
    [field: SerializeField] private Collider2D _coll;
    [field: SerializeField] private GameObject _breakingColl;
    [field: SerializeField] private float _minVelocity;
    [field: SerializeField] private LayerMask _modifiedLayer;
    [field: SerializeField] private float _ignoreTime = 0.1f;

    [SyncVar(hook = nameof(OnDangerousChanged))] private bool _isDangerous;
    private bool _appliedDangerous;
    private bool _isInhaling;
    private GameObject _ignorePlayer;
    private float _ignoreEndTime;
    private LayerMask _originInclude;
    private LayerMask _originForceSend;
    private LayerMask _originForceReceive;

    public GameObject IgnorePlayer => Time.time < _ignoreEndTime ? _ignorePlayer : null;

    protected override void Awake()
    {
        base.Awake();
        _originInclude = _coll.includeLayers;
        _originForceSend = _coll.forceSendLayers;
        _originForceReceive = _coll.forceReceiveLayers;
    }

    protected override void Start()
    {
        base.Start();
        ApplyDangerous(_isDangerous);
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!isOwned) return;

        UpdateDangerous();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_ignorePlayer == null) return;
        if (ReferenceEquals(collision.gameObject, _ignorePlayer)) return;

        _ignorePlayer = null;
    }

    public override void Inhalation(Transform accessor)
    {
        base.Inhalation(accessor);
        _isInhaling = true;
    }

    public override void StopInhale(GameObject accssor)
    {
        base.StopInhale(accssor);
        _isInhaling = false;
    }

    public override void Shooting(Vector2 force)
    {
        base.Shooting(force);

        var root = GetFixedPointRootTransform();
        _ignorePlayer = root != null ? root.gameObject : null;
        _ignoreEndTime = Time.time + _ignoreTime;
    }

    public override void OnStopAuthority()
    {
        _isInhaling = false;
        _ignorePlayer = null;
        ApplyDangerous(_isDangerous);
    }

    private void UpdateDangerous()
    {
        bool dangerous = !_isInhaling && !_isFixed
                         && _rigidbody.velocity.sqrMagnitude > _minVelocity * _minVelocity;

        if (dangerous == _appliedDangerous) return;

        ApplyDangerous(dangerous);
        _isDangerous = dangerous;
        CmdSetDangerous(dangerous);
    }

    [Command(requiresAuthority = false)]
    private void CmdSetDangerous(bool value)
    {
        _isDangerous = value;
    }

    private void OnDangerousChanged(bool oldValue, bool newValue)
    {
        if (isOwned) return;

        ApplyDangerous(newValue);
    }

    private void ApplyDangerous(bool value)
    {
        _appliedDangerous = value;
        _breakingColl.SetActive(value);
        _coll.includeLayers = value ? _modifiedLayer : _originInclude;
        _coll.forceSendLayers = value ? _modifiedLayer : _originForceSend;
        _coll.forceReceiveLayers = value ? _modifiedLayer : _originForceReceive;
    }
}
