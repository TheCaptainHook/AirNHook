using UnityEngine;
// public enum ConductivityType
// {
//     Conductor,   // 비절연체 (전기가 통함)
//     Insulator    // 절연체 (전기가 안 통함)
// }
public interface IInteractable
{
    // public ConductivityType _conductivityType { get; set;}

    public void Interaction(Transform accessor);

    public bool CanInteract();

    public bool Interacting(bool value, GameObject player);
    
    public ObjectTypeEnum GetObjectType();

    public void ShowEButton();
    
    public void HideEButton();
}