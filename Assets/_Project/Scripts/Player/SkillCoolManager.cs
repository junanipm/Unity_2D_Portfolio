using System.Collections.Generic;
using UnityEngine;

public class SkillCoolManager : MonoBehaviour
{

  private AnimatorConverter animConverter;

    void Awake()
    {
        animConverter = GetComponent<AnimatorConverter>();
    }


    private readonly Dictionary<PlayerState, float> readyTimes = new Dictionary<PlayerState, float>();


    public bool CanUseSkill(PlayerState state) => GetRemaining(state) <= 0f;

    public void StartCooldown(PlayerState state)
    {
        readyTimes[state] = Time.time + GetDuration(state);
    }

    public float GetCooldownProgress(PlayerState state)
    {
        float duration = GetDuration(state); 
        if(duration <= 0f) return 0f;

        return Mathf.Clamp01(GetRemaining(state) / duration);
    }

    private float GetRemaining(PlayerState state)
    {
        return readyTimes.TryGetValue(state, out float readyTime) ? readyTime - Time.time : 0f;
    }
    private float GetDuration(PlayerState state) => animConverter.FindMode(state).skillCooldown;
}
