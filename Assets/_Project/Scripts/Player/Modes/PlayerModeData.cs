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
}