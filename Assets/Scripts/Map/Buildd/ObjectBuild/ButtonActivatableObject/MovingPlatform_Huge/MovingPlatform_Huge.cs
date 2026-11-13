using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;


public enum MovingPlatform_Huge_State
{
    Blue,
    Yellow,
    Red,
    Recover
}

public class MovingPlatform_Huge : ActivatableObjectEntity
{

    [CustomHeader("Moving Platform_Huge")]
    [Tooltip("True : Top to Bottom, False : Bottom to Top")]
    public bool _isTopToBottom;
    private MovingPlatform_Huge_Net MovingPlatform_Huge_Net;
    private MovingPlatform_Huge_Net MP_Huge_Net 
    {
        get
        {
            if(MovingPlatform_Huge_Net == null)  MovingPlatform_Huge_Net = GetComponent<MovingPlatform_Huge_Net>();
            return MovingPlatform_Huge_Net;
        } 
    }

    [ReadOnly] public MovingPlatform_Huge_State _currentState;
    [ReadOnly] public MovingPlatform_Huge_State _prevState;
    private bool _onReady = false;
    public bool _onActive = false;

#region  Animation
    private Animator _ani;
    private Animator Ani
    {
        get
        {
            if(_ani == null) _ani = GetComponent<Animator>();
            return _ani;
        }
    }

    [SerializeField] Animator _steamEffect_animator_1;
    [SerializeField] Animator _steamEffect_animator_2;

    private readonly int _to_blue = Animator.StringToHash("ToBlue");
    private readonly int _to_yellow = Animator.StringToHash("ToYellow");
    private readonly int _to_red = Animator.StringToHash("ToRed");

    private void Animation_Set(MovingPlatform_Huge_State state)
    {
        _prevState = state;
        switch(state)
        {
            case MovingPlatform_Huge_State.Blue:
                Ani.SetTrigger(_to_blue);
            break;
            case MovingPlatform_Huge_State.Yellow:
                Steam_Effect_Animation();
                Ani.SetTrigger(_to_yellow);
            break;
            case MovingPlatform_Huge_State.Red:
                Ani.SetTrigger(_to_red);
            break;
            case MovingPlatform_Huge_State.Recover:
                Steam_Effect_Animation();
                Ani.SetTrigger(_to_yellow);
            break;

        }
    }
    private void Steam_Effect_Animation()
    {
        _steamEffect_animator_1.gameObject.SetActive(true);
        _steamEffect_animator_2.gameObject.SetActive(true);
        

    }
    private void Steam_Effect_Animation_Off()
    {
        _steamEffect_animator_1.gameObject.SetActive(false);
        _steamEffect_animator_2.gameObject.SetActive(false);
    }
#endregion


#region  GET,SET (Will take care this logic
    public override T GetData<T>()
    {
        if (typeof(T) == typeof(ButtonActivatableObjectStruct))
        {
            return (T)(object)new ButtonActivatableObjectStruct(id,transform.position, transform.rotation, transform.localScale,activeRequirAmount,indicatorStruct,_isTopToBottom);
        }

        return default(T);
    }

    public override async void SetData<T>(T data)
    {
        if (typeof(T) == typeof(ButtonActivatableObjectStruct))
        {
            util = new Util();
            ButtonActivatableObjectStruct objData = (ButtonActivatableObjectStruct)(object)data;
            ButtonActivatedObjectStruct = objData;
        }
        Debug.Log($"{ButtonActivatedObjectStruct.indicatorStruct.indicator}");
        _isTopToBottom = ButtonActivatedObjectStruct.isTopToBottom;

        if(Application.isPlaying)
        {
            AdditionalInspectorConfig();

            Net.Server_InitSync();
            await util.Delay(() => { CheckActiveRequirAmount(); });
        }
        
        //Moving Platform
        // paths = ConvertPaths(ButtonActivatedObjectStruct.paths);
        // moveSpeed = ButtonActivatedObjectStruct.moveSpeed;

        // if (Application.isPlaying)
        // {
        //     MovingPlatform_Net.Server_InitSync();

        //     await util.Delay(() => { CheckActiveRequirAmount(); });
        // }

    }
#endregion

    [Space(20)]
    [Header("Object Param")]
    
    [Space(5)]
    public float _blueCoolTime;
    [ReadOnly] public float _cur_blueCoolTime;
    
    [Space(5)]
    public float _yellowCoolTime;
    [ReadOnly] public float _cur_yellowCoolTime;

    
    [Space(5)]
    [ReadOnly] public float _cur_redCooltime;
    public float _redCooltime;
    public float _red_speed;

    [Space(5)]
    public float _recover_speed;
    [SerializeField] private float slowDownDistance = 2f; // 이 거리부터 감속
    [SerializeField] private float minSpeed = 0.2f; 


    void FixedUpdate()
    {
        if(_onReady && _onActive)
        {
            StateCheck();
        }
    }

    public override void Clean()
    {
        _onReady = false;
        _onActive = false;
        Ani.Rebind();
        Ani.Update(0f);
    }

    #region State
    private void StateCheck()
    {
        switch (_currentState)
        {
            case MovingPlatform_Huge_State.Blue:
                Blue();
                break;
            case MovingPlatform_Huge_State.Yellow:
                Yellow();
                break;
            case MovingPlatform_Huge_State.Red: 
                //Drop
                Red();
                break;
            case MovingPlatform_Huge_State.Recover:
                //Recovery
                Recover();
                break;
        }


        //animation Set
        if(_currentState != _prevState)
        {
            //Sync
            //Sync


            Animation_Set(_currentState);
        }

    }

    private void Blue()
    {
        _cur_blueCoolTime -= Time.fixedDeltaTime;
        if(_cur_blueCoolTime <= 0)
        {
            _currentState = MovingPlatform_Huge_State.Yellow;
            _cur_blueCoolTime = _blueCoolTime;
        }
    }
    private void Yellow()
    {
         _cur_yellowCoolTime -= Time.fixedDeltaTime;
        if(_cur_yellowCoolTime <= 0)
        {
            if(_isTopToBottom)
            {
                Steam_Effect_Animation_Off();
                 _currentState = MovingPlatform_Huge_State.Red;
            }

            else 
            { 
                _currentState = MovingPlatform_Huge_State.Recover;
            }
        }
    }
    private void Red()
    {
        if(transform.position == (Vector3)_endPosition)
        {
            _cur_redCooltime -= Time.fixedDeltaTime;
            if(_cur_redCooltime <= 0)
            {
                _cur_yellowCoolTime = _yellowCoolTime;
                _currentState = MovingPlatform_Huge_State.Recover;
                _isTopToBottom = false;
            }

            return;
        }

        Vector2 pos = transform.position;
        float dist = Vector2.Distance(pos, _endPosition);

        // 남은 거리 비율만큼 감속 (멀면 t=1이라 속도 a 그대로)
        float t = Mathf.Clamp01(dist / slowDownDistance);
        float curSpeed = Mathf.Max(_red_speed * t, minSpeed);

        Vector2 next = Vector2.MoveTowards(pos, _endPosition, curSpeed * Time.fixedDeltaTime);
        transform.position = next;

        if ((next - _endPosition).sqrMagnitude < 0.0001f)
        {
            transform.position = _endPosition;
            _cur_redCooltime = _redCooltime;
        }
    }
    private void Recover()
    {
        Vector2 next = Vector2.MoveTowards(_rb.position, _startPosition, _recover_speed * Time.fixedDeltaTime);
        _rb.MovePosition(next);   // 이게 빠져 있었음

        if((next - _startPosition).sqrMagnitude < 0.0001f)
        {
            _cur_blueCoolTime = _blueCoolTime;
            _isTopToBottom = true;
            
            _cur_yellowCoolTime = _yellowCoolTime;
            _currentState = MovingPlatform_Huge_State.Blue;
            Steam_Effect_Animation_Off();
        }
    }
#endregion
    

    public override void Activation()
    {
        if(!_onActive)
        {
            // power on    
            _onActive = true;
        }
        
    }
    public override void Deactivated()
    {
        _onActive = false;
        //power off
    }

    protected override void AdditionalInspectorConfig()
    {
        StartCoroutine(Delay());
        // Calcuration();

    }



#region  Init
    [Header("target Floor layer")]
    private float _rayMin = 3;
    private float _rayMax = 10;


    [ReadOnly] [SerializeField] private Vector2 _startPosition;
    [ReadOnly] public Vector2 _endPosition;
    
    private void Calcuration()
    {
        if (CheckBelowLayer(out Vector2 point))
        {
            
            _startPosition = ButtonActivatedObjectStruct.position;
            _endPosition = point;

            if(NetworkServer.active) MP_Huge_Net._endPosition = _endPosition;
            
            if (_isTopToBottom)
            {
                _cur_blueCoolTime = _blueCoolTime;
                _currentState = MovingPlatform_Huge_State.Blue;
                // Server Sync
                if(NetworkServer.active) MP_Huge_Net.Server_Change_State_Blue();
            }
            else
            {
               transform.position = _endPosition; 
               _cur_redCooltime = _redCooltime;
               
                _currentState = MovingPlatform_Huge_State.Red;
            }  
            
            //Initialization
            _onReady = true;

        }
        else
        {
            Debug.Log("No floor detected below the platform.");
        }
    }

    #endregion

    #region Util
    private float rayLength = 10f;
    [SerializeField] private LayerMask targetLayer;

    private RaycastHit2D[] _hitBuffer = new RaycastHit2D[20];
    private ContactFilter2D _filter;
    private bool CheckBelowLayer(out Vector2 point)
    {
        point = new Vector2();

        _filter = new ContactFilter2D();
        _filter.useTriggers = true; 
        _filter.useLayerMask = false;   

        Vector2 origin = transform.position;

        int count = Physics2D.Raycast(origin, -transform.up, _filter, _hitBuffer, rayLength);

        for (int i = 0; i < count; i++)
        {
            Collider2D col = _hitBuffer[i].collider;

            if (col.gameObject == gameObject) continue;
            if ((targetLayer.value & (1 << col.gameObject.layer)) != 0)
            {
                point = _hitBuffer[i].point;
                return true;
            }
        }

        return false;
    }
#endregion

    IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
        Calcuration();
    }


#region Editor

    void OnDrawGizmos()
    {
        Vector3 origin = transform.position;
        Vector3 dir = -transform.up;   // 로컬 y축 반대 방향
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, rayLength);

        bool found = false;
        foreach (var hit in hits)
        {
            if (hit.collider == null || hit.collider.gameObject == gameObject) continue;
            if ((targetLayer.value & (1 << hit.collider.gameObject.layer)) == 0) continue;

            Gizmos.color = Color.green;
            Gizmos.DrawLine(origin, hit.point);
            Gizmos.DrawWireSphere(hit.point, 0.2f);   // 맞은 지점
            found = true;
            break;
        }

        if (!found)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin, origin + dir * rayLength);
        }

    }
#endregion

}
