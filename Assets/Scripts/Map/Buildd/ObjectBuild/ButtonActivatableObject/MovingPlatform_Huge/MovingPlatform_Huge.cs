using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform_Huge : ActivatableObjectEntity
{

    private MovingPlatform_Huge_Net MovingPlatform_Huge_Net;
    private MovingPlatform_Huge_Net MP_Huge_Net { get { MovingPlatform_Huge_Net ??= GetComponent<MovingPlatform_Huge_Net>(); return MovingPlatform_Huge_Net; } }



#region  GET,SET (Will take care this logic
    public override async void SetData<T>(T data)
    {

        if (typeof(T) == typeof(ButtonActivatableObjectStruct))
        {
            util = new Util();
            ButtonActivatableObjectStruct objData = (ButtonActivatableObjectStruct)(object)data;
            ButtonActivatedObjectStruct = objData;
        }

        AdditionalInspectorConfig();
        
        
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


    protected override void AdditionalInspectorConfig()
    {
        StartCoroutine(Delay());
        // Calcuration();
    }



#region  Init
    [Header("target Floor layer")]
    private float _rayMin = 3;
    private float _rayMax = 10;


    [ReadOnly] [SerializeField] private Vector2 _endPosition;
    
    private void Calcuration()
    {
        if (CheckBelowLayer(out float distance))
        {
            _endPosition = transform.position - new Vector3(0, distance);
            MP_Huge_Net._endPosition = _endPosition;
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
    private bool CheckBelowLayer(out float foundCollider)
    {
        foundCollider = 0;

        _filter = new ContactFilter2D();
        _filter.useTriggers = true;     // 트리거 콜라이더도 포함
        _filter.useLayerMask = false;   // 레이어는 아래에서 직접 걸러냄

        Vector2 origin = transform.position;

        int count = Physics2D.Raycast(origin, Vector2.down, _filter, _hitBuffer, rayLength);

    #if UNITY_EDITOR
        Debug.DrawRay(origin, Vector2.down * rayLength, Color.yellow);
    #endif

        for (int i = 0; i < count; i++)
        {
            Collider2D col = _hitBuffer[i].collider;
            // Debug.Log("Detected collider: [ " + col.name + " ]  at distance: " + _hitBuffer[i].distance);

            if (col.gameObject == gameObject) continue;
            if ((targetLayer.value & (1 << col.gameObject.layer)) != 0)
            {
                foundCollider = _hitBuffer[i].distance;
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

}
