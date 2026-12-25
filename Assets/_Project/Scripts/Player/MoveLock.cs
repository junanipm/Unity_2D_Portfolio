using System;

[Flags]
public enum MoveLock
{
    None       = 0,
    Dialogue   = 1 << 0,  // 대화
    Cutscene   = 1 << 1,  // 보스 등장, 클리어 연출
    SceneMove  = 1 << 2,  // 씬 전환
    Dead       = 1 << 3,
    Attacking  = 1 << 4,
    Knockback  = 1 << 5,
    Dashing    = 1 << 6,
    Skill      = 1 << 7,
    Converting = 1 << 8,  // 색 변환

    // 묶음: 게임 외적으로 플레이어를 멈춘 상태
    Paused = Dialogue | Cutscene | SceneMove
}
