using UnityEngine;
using UnityEngine.Events;
/// <summary>
/// A stationary NPC that opens one window when the player interacts.
/// Which window it opens is chosen in the Inspector, so a single
/// script serves the blacksmith, the trainer and any future station.
/// </summary>
public class UpgradeStation : MonoBehaviour, IInteractable
{
    [SerializeField] private string stationName = "Blacksmith";
    // Wired in the Inspector, exactly like a Button onClick event
    [SerializeField] private UnityEvent onInteract;
    public string InteractionPrompt => $"Talk to {stationName}";
    public void Interact(GameObject interactor)
    {
        onInteract.Invoke();
    }
}