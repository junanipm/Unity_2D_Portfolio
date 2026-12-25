using UnityEngine;

// 색 모드 하나의 정보. 모드마다 에셋을 하나씩 만든다
[CreateAssetMenu(fileName = "ModeData", menuName = "LastBlessing/Player Mode Data")]
public class PlayerModeData : ScriptableObject
{
    public PlayerState state;

    [Header("캐릭터")]
    public RuntimeAnimatorController animator;
    public Material emissionMaterial;
    public Material trailMaterial;
    public Vector3 trailPosition;

    [Header("색 전환 이펙트")]
    public string changeTrigger;
    public Color changeColor = Color.white;

    [Header("UI")]
    public Sprite icon;
    public Sprite stateFrame;
    public Sprite skillFrame;
    public Sprite staminaBar;
    public Sprite skillIcon;
    public Vector2 skillIconSize;
    public Vector2 skillIconOffset;

    [Header("전투")]
    public Vector2 attackSize;     // 기본 공격 범위의 크기
    public Vector2 attackOffset;   // 기본 공격 범위의 위치
    public float skillCooldown;    // 스킬 쿨타임(초)
}