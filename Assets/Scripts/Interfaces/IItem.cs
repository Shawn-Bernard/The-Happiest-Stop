using UnityEngine;

public interface IItem 
{
    public void TakeItem();
    public void RemoveItem();

    AudioClip PickedUpAudio { get; }
    AudioClip DroppedAudio { get; }
}
