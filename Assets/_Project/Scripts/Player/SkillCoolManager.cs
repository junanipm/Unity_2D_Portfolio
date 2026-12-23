using System.Collections.Generic;
using UnityEngine;

public class SkillCoolManager : MonoBehaviour
{
    private AnimatorConverter animConverter;
    
    private readonly Dictionary<PlayerState, float> durations = new Dictionary<PlayerState, float>()
    {
        {PlayerState.Blue,5f},
        {PlayerState.Yellow, 10f},
        {PlayerState.Purple, 5f},
        {PlayerState.White, 0f}
    };


    private readonly Dictionary<PlayerState, float> readyTimes = new Dictionary<PlayerState, float>();

    void Awake()
    {
        animConverter = GameObject.FindGameObjectWithTag("Player").GetComponent<AnimatorConverter>();
    }
    
    public PlayerState GetCurrentState() => animConverter.currentState;
    
    public bool CanUseSkill(PlayerState state) => GetRemaining(state) <= 0f;

    public void StartCooldown(PlayerState state)
    {
        readyTimes[state] = Time.time + durations[state];
    }

    public float GetCooldownProgress(PlayerState state)
    {
        float duration = durations[state];
        if(duration <= 0f) return 0f;

        return Mathf.Clamp01(GetRemaining(state) / duration);
    }

    private float GetRemaining(PlayerState state)
    {
        return readyTimes.TryGetValue(state, out float readyTime) ? readyTime - Time.time : 0f;
    }
}
