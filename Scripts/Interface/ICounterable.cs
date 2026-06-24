using UnityEngine;

public interface ICounterable
{
    public bool CanbeCountered {  get; }
    public void HandleCounter();
}
