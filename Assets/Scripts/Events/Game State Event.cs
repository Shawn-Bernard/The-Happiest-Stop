using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Game State Event", menuName = "Events/Game State Event")]
public class GameStateEvent : ScriptableObject
{
    public UnityAction onSwitchToGameplay;
    public UnityAction onSwitchToMenu;
    public UnityAction onSwitchToPause;
    public UnityAction onSwitchToOptions;
    public UnityAction onSwitchToGameOver;
    public UnityAction onSwitchToWinner;
    public UnityAction onSwitchToLastState;
    public UnityAction onRecallState;
    public void SwitchToGameplay() => onSwitchToGameplay?.Invoke();

    public void SwitchToMenu() => onSwitchToMenu?.Invoke();

    public void SwitchToPause() => onSwitchToPause?.Invoke();

    public void SwitchToOptions() => onSwitchToOptions?.Invoke();

    public void SwitchToGameOver() => onSwitchToGameOver?.Invoke();
    public void SwitchToWinner() => onSwitchToWinner?.Invoke();

    public void SwitchToLastState() => onSwitchToLastState?.Invoke();

    public void RecallState() => onRecallState?.Invoke();
}
