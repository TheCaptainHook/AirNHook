using Mirror;
using System.Collections;
using UnityEngine;

public class EraseField_Character_Net : ActivatableObject_Net_Entity
{
    //Shader
    [SerializeField] private GameObject _EnergyField_obj;
    private SpriteRenderer _EnergyField_sr;
    private Material _Mat {
        get{
            if(_EnergyField_sr == null) _EnergyField_sr = _EnergyField_obj.GetComponent<SpriteRenderer>(); 
            return _EnergyField_sr.material;
            }
        }

    //Shader
    [SerializeField] private GameObject _Light2D_obj;
    [SerializeField] private GameObject _EnergyField_light_obj;

    [SerializeField] private SpriteRenderer _EraseField_Field_sr;


    protected override void Active()
    {
        Active(true);
    }
    protected override void Deactive()
    {
        Active(false);
    }

    public override void Clean_Value()
    {
        LightSet(false);
        _Mat.SetFloat(opacityID, 1);
        _EraseField_Field_sr.color = new Color(_EraseField_Field_sr.color.r, _EraseField_Field_sr.color.g, _EraseField_Field_sr.color.b, 1);
    }
    
    [Server]
    public override void Server_PlayUniqueEffect(uint id)
    {
        var item = NetworkClient.spawned.TryGetValue(id, out var identity) ? identity : null;
        if (item != null)
        {
            TRpc_PlayUniqueEffect(identity.connectionToClient, item.gameObject);
        }
    }
    [TargetRpc]
    private void TRpc_PlayUniqueEffect(NetworkConnection con,GameObject obj)
    {
        if (obj.TryGetComponent(out IDamageable component)) component.TakeDamage(DamageType.Fire);
    }

   private void Active(bool onOff)
    {
        LightSet(!onOff);
        onActive = onOff;

        if (effectCoroutine != null) StopCoroutine(effectCoroutine);
        effectCoroutine = StartCoroutine(EffectCo(!onOff));
    }

    [SerializeField] private float onoffDuration_rate = 1;

    readonly int opacityID = Shader.PropertyToID("_Opacity");

    Coroutine effectCoroutine;
    

    // [SerializeField] private float _fadeSpeed =1;
    [SerializeField] private float _fadeDuration = 1;

    IEnumerator EffectCo(bool onOff)
    {
        Color curCol = _EraseField_Field_sr.color;
        float shader_cur_opacity = _Mat.GetFloat(opacityID);
        
        Color targetCol = curCol;
        targetCol.a = onOff ? 1 : 0; 
        float shader_target_opacity = onOff ? 1 : 0;
        
        if(onOff) Col.enabled = true;

        float elapsed = 0;

        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _fadeDuration);

            _EraseField_Field_sr.color = Color.Lerp(curCol, targetCol, t);
            _Mat.SetFloat(opacityID, Mathf.Lerp(shader_cur_opacity, shader_target_opacity, t));
            yield return null;
        }

        if(!onOff) Col.enabled= false;

    }

    private void LightSet(bool onoff)
    {
       
        _Light2D_obj.SetActive(onoff);
        _EnergyField_light_obj.SetActive(onoff);
    }
}
