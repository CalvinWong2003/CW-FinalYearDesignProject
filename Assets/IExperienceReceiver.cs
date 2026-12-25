using UnityEngine;

public interface IExperienceReceiver
{
    int ExpToNextLevel { get; }
    void GainExp(float amount);
}
