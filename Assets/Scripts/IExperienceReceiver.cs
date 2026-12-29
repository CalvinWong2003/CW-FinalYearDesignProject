using UnityEngine;

public interface IExperienceReceiver
{
    float ExpToNextLevel { get; }
    void GainExp(float amount);
}
