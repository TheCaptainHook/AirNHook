using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class MovingPlatform_Huge_Net : ActivatableObject_Net_Entity
{
    private MovingPlatform_Huge _mh;
    private MovingPlatform_Huge MH
    {
        get
        {
            if(_mh == null) _mh = GetComponent<MovingPlatform_Huge>();
            return _mh;
        }
    }


    [SyncVar] public Vector2 _endPosition;
    // [SyncVar] public MovingPlatform_Huge_State _state;
    
    [SyncVar(hook = nameof(OnSnapshot))]
    public PlatformSnapshot _snap;

#region Sync

#region Server
    [Server]
    public void Server_Change_State_Blue() //Serve, Only Sync State Blue.
    {
        _snap = new PlatformSnapshot
        {
            stateStartTime =  NetworkTime.time,
            server_cooltime = MH._cur_blueCoolTime
        };
        
        // Debug.Log($"Server Change State Blue : {_snap.server_cooltime}");

    }
#endregion //Server

#region RPC
    
#endregion //Rpc

    private void OnSnapshot(PlatformSnapshot oldS, PlatformSnapshot newS)
    {
        if (isServer) return; 

        ApplySnapshot(newS);
    }

    private void ApplySnapshot(PlatformSnapshot snap)
    {
        float elapsed = (float)(NetworkTime.time - snap.stateStartTime); 
        elapsed = Mathf.Max(0f, elapsed);                
        elapsed = Mathf.Min(elapsed, snap.server_cooltime); 

        if(MH._currentState != MovingPlatform_Huge_State.Blue)
        {
            MH._cur_blueCoolTime = snap.server_cooltime;
            transform.position = MH.ButtonActivatedObjectStruct.position;

            MH._currentState = MovingPlatform_Huge_State.Blue;
        }

        FastForward(elapsed, snap);
    }
    void FastForward(float elapsed, PlatformSnapshot s)
    {
        Debug.Log($"Server Cooltime : {s.server_cooltime}, elapsed : {elapsed}\n Client Cooltime : {MH._cur_blueCoolTime}");
        MH._cur_blueCoolTime = Mathf.Max(0f, s.server_cooltime - elapsed);
    }

#endregion //Sync



}   


public struct PlatformSnapshot
{
    public double stateStartTime;   // 서버 NetworkTime
    public float server_cooltime;      // Blue cooltime.
}