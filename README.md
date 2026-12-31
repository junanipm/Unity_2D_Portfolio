# Last Blessing

![Unity](https://img.shields.io/badge/Unity-6000.0.44f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-PC-blue)



<img src="https://github.com/user-attachments/assets/314f498e-c487-4c25-9192-2e2b2b770e3e" width="100%" alt="Last Blessing 메인 이미지">


색을 바꿔 가며 싸우는 2D 액션 플랫포머. 보스를 처치하며 세상에 색을 되찾아 가고, 색을 되찾을 때마다 새로운 무기와 스킬을 얻습니다.
<br>
<br>

## 개요
| 항목 | 내용 |
| --- | --- |
| 개발 기간 | 2025.03 ~ 2025.11 (리팩토링 2026.12) |
| 개발 인원 | 5명 (기획 1, 개발 1, 아트 3) |
| 담당 | 프로그래밍 전체, 시스템 기획 보조 |
| 기술 | C#, Unity 6000.0.44f1, UGUI, URP, Shader Graph, Cinemachine |
| 전시 | 지스타 2025 (학과 부스 인기투표 1위), 글로벌 게임 챌린지, Geeks Awards |
| 영상 | [플레이 영상](https://youtu.be/TjwIxO0GERE) |
| 다운로드 | [Google Drive](https://drive.google.com/file/d/14C9ZRfjmuWxwsIqsy7G-Xf4BqqQzjwn9/view?usp=sharing) |

## 플레이 영상

https://github.com/user-attachments/assets/374db197-5e83-4456-84c6-760bcdece79e

## 인게임 스크린샷
<table>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/ff09c4af-fdaa-40e0-9aff-dcb7e6783cf4" width="400" height="250" alt="인게임 화면 1"></td>
    <td><img src="https://github.com/user-attachments/assets/1a42809e-84ea-4f0d-a781-7993784b5804" width="400" height="250" alt="인게임 화면 2"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/c32b9c13-d258-4d49-8df6-7a1230c6d0e4" width="400" height="250" alt="인게임 화면 3"></td>
    <td><img src="https://github.com/user-attachments/assets/e2aa5bda-1a1a-4ad2-bd13-1ba7ead6d804" width="400" height="250" alt="인게임 화면 4"></td>
  </tr>
</table>

## 목차

1. [만든 기능](#만든-기능)
2. [주요 구현](#주요-구현)
3. [그 밖의 구현](#그-밖의-구현)
4. [폴더 구조](#폴더-구조)
5. [조작 방법](#조작-방법)

## 만든 기능

| 기능 | 내용 | 리팩토링 결과 |
| --- | --- | --- |
| 색 변신 | Q / E로 색을 바꾸고 공격, 스킬, UI를 함께 교체 | 색별 값을 ScriptableObject로 분리 |
| 모드별 전투 | 같은 입력이 색마다 다른 공격과 스킬로 동작 | 색 비교 분기 12곳 → 0곳 |
| 스킬 | 색별 쿨타임, 블루 돌진 베기, 퍼플 차지 공격 | 쿨타임의 매 프레임 메모리 할당 제거 |
| 피해 처리 | 화살, 근접 공격, 스킬이 몹과 보스에게 피해를 줌 | `IDamageable` 하나로 통일 |
| 보스 | 위치에 따라 패턴이 바뀌는 보스, 크리스탈 기믹 | 퍼플 보스 423줄 → 135줄 |
| 이동 | 대시, 발판 내려가기, 지면 판정, 이동 잠금 | 지면 검사 프레임당 2번 → 1번 |
| 일반 몹 | 순찰, 낭떠러지 감지, 추적. 근접과 원거리 | 스크립트 5개 1,011줄 → 626줄 |
| UI | 체력, 스태미나, 포션, 쿨타임 표시 | `UIManager` 432줄 → 282줄 |
| 이펙트, 효과음 | 자주 쓰는 이펙트, 화살, 소리를 재사용 | 효과음 재생 시 생성 0회 |
| Emission 셰이더 | 스프라이트를 그대로 쓰면서 색과 밝기를 조절 | |

전시가 끝난 뒤 코드를 다시 읽고 [PR 15개](https://github.com/junanipm/Unity_2D_Portfolio/pulls?q=is%3Apr+is%3Amerged)로 나눠 리팩토링했습니다. 전체 스크립트는 9,596줄에서 7,318줄로 줄었고, 버그 20건 이상을 함께 고쳤습니다. 리팩토링 코드 작성에는 Claude를 활용했고, 적용할 제안을 고르는 일과 플레이 테스트, 커밋은 직접 했습니다.

## 주요 구현

코드는 설명에 필요한 부분만 발췌했습니다.

### 1. 모드별 전투 구조 (전략 패턴)

마우스 입력은 같지만 색에 따라 다른 공격과 스킬이 나감.

- **문제**: 색을 하나 추가하려면 공격, 스킬, 피격 코드를 모두 찾아 분기를 늘려야 함
- **원인**: 색마다 다른 행동을 `PlayerCombat` 하나가 모두 알고 있음
- **과정**: 공통 동작은 `CombatMode`에 두고 색마다 클래스로 나눔. `PlayerCombat`은 현재 모드에 입력만 넘김
- **결과**: 분기 12곳 → 0곳, 스킬 조건 검사 4곳 → 1곳

```csharp
// 이전: PlayerCombat.cs
if (Input.GetKeyDown(KeyCode.Mouse1))
{
    if (animConverter.currentState == PlayerState.Blue)
        BlueSkill();
    else if (animConverter.currentState == PlayerState.Yellow)
    {
        // 옐로 스킬 조건 검사와 실행
    }
    else if (animConverter.currentState == PlayerState.Purple)
    {
        PurpleSkill();
        anim.SetTrigger("Skill");
    }
}
```

```csharp
// 이후: PlayerCombat.cs
modes = new Dictionary<PlayerState, CombatMode>
{
    { PlayerState.White, new WhiteMode(this) },
    { PlayerState.Blue, new BlueMode(this) },
    { PlayerState.Yellow, yellowMode },
    { PlayerState.Purple, purpleMode }
};

if (Input.GetKeyDown(KeyCode.Mouse0)) CurrentMode.OnAttackPressed();
if (Input.GetKeyDown(KeyCode.Mouse1)) CurrentMode.OnSkillPressed();
```

### 2. 피해 처리 (인터페이스)

화살, 근접 공격, 스킬이 몹과 보스에게 피해를 줌.

- **문제**: 적이 늘 때마다 화살, 근접 공격, 스킬 코드를 모두 고쳐야 함
- **원인**: 적마다 피해 함수의 이름과 매개변수가 달라, 공격하는 쪽이 적의 종류를 하나씩 확인함
- **과정**: 피해를 받는 대상은 `IDamageable`을 구현하고, 공격은 이 인터페이스만 호출하게 함
- **결과**: 적이 늘어도 공격 코드를 고칠 필요가 없음. 맞기만 하는 크리스탈은 `Enemy` 상속을 없애 127줄 → 60줄

```csharp
// 이전: Projectile.cs
Enemy enemy = other.GetComponent<Enemy>();
if (enemy != null) enemy.EnemyOnDamaged(damage, 3);

YellowBossCombat yellowBossCombat = other.GetComponent<YellowBossCombat>();
if (yellowBossCombat != null) yellowBossCombat.OnDamaged(damage);

FinalBossCombat finalBossCombat = other.GetComponent<FinalBossCombat>();
if (finalBossCombat != null) finalBossCombat.OnDamaged(damage);
```

```csharp
// 이후: IDamageable.cs
public interface IDamageable
{
    bool IsAlive { get; }
    Vector3 Position { get; }
    void TakeDamage(in DamageInfo info);
}

// 이후: Projectile.cs
if (!other.TryGetComponent(out IDamageable target) || !target.IsValidTarget()) return;
target.TakeDamage(new DamageInfo(damage, 3f, transform.position));
```

### 3. 이동 잠금 (비트 플래그)

대화, 보스 연출, 씬 전환 중에는 플레이어를 멈춤.

- **문제**: 연출 중에 대화가 끝나면, 아직 멈춰 있어야 할 플레이어가 풀릴 수 있음
- **원인**: 대화, 연출, 씬 전환이 `playerPaused` 하나를 같이 켜고 꺼서, 누가 멈췄는지 알 수 없음
- **과정**: 멈춘 이유를 비트로 나눔. 자기가 건 이유만 풀고, 하나라도 남아 있으면 계속 멈춤
- **결과**: 변수를 직접 바꾸는 파일 9개 → 0개

```csharp
// 이전: 파일 9개가 같은 변수를 직접 변경
playerController.playerPaused = true;
playerController.playerPaused = false;
```

```csharp
// 이후: MoveLock.cs
[Flags]
public enum MoveLock
{
    None      = 0,
    Dialogue  = 1 << 0,  // 대화
    Cutscene  = 1 << 1,  // 보스 등장, 클리어 연출
    SceneMove = 1 << 2,  // 씬 전환
    // ...
}

// 이후: PlayerController.cs
public void Lock(MoveLock reason) => pauseLocks |= reason;

public void Unlock(MoveLock reason)
{
    pauseLocks &= ~reason;
    // ...
}
```

### 4. 블루 스킬: 돌진 베기 (BoxCast)

바라보는 방향으로 돌진하고, 지나온 길에 있는 적을 한 번에 벰.

- **문제**: 얇은 기둥이나 모서리를 뚫고 지나감. 콜라이더가 여러 개인 적은 여러 번 맞을 수 있음
- **원인**: Raycast는 두께가 없는 선이라 장애물을 놓침. 피해 판정은 콜라이더마다 따로 실행됨
- **과정**: 콜라이더 너비를 반영한 BoxCast로 벽을 검사하고, 맞은 적은 HashSet에 모아 중복을 없앰
- **결과**: 벽을 통과하는 현상이 다시 나오지 않음. 적 종류마다 반복하던 판정 3벌도 하나로 합침

```csharp
// 이전
hit  = Physics2D.Raycast(rigid.position, direction, checkDistance, LayerMask.GetMask("Wall"));
hit2 = Physics2D.Raycast(rigid.position, direction, checkDistance, LayerMask.GetMask("Platform"));
```

```csharp
// 이후: BlueMode.cs
return Physics2D.BoxCast(origin, size, 0f, direction, WallCheckDistance, wallLayers).collider != null;

// 콜라이더가 여러 개인 적도 한 번만 맞게 한다
var targets = new HashSet<IDamageable>();
foreach (Collider2D hit in hits)
{
    if (hit.TryGetComponent(out IDamageable target) && target.IsValidTarget())
        targets.Add(target);
}
```

### 5. 피격 이펙트와 화살 (오브젝트 풀)

공격이 맞을 때 나오는 이펙트와 플레이어의 화살을 재사용함.

- **문제**: 공격이 맞을 때마다 이펙트를 만들고 0.3초 뒤 파괴함. 여러 적을 베면 한 프레임에 몰림
- **원인**: 같은 이펙트를 재사용할 방법이 없음. 할당이 쌓이면 가비지 컬렉션 때 끊길 수 있음
- **과정**: 끝난 이펙트는 꺼서 풀에 돌려놓고 다시 꺼내 씀. 화살은 꺼낼 때 맞았다는 표시를 초기화함
- **결과**: 피격 이펙트와 플레이어 화살의 반복 생성 제거

```csharp
// 이전: PlayerCombat.cs
GameObject effect = Instantiate(strikeEffect, enemy.gameObject.transform.position, randomRotation);
Destroy(effect, 0.32f);
```

```csharp
// 이후: PoolManager.cs
public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : PooledObject
{
    var obj = Instance.GetPool(prefab).Get();
    obj.transform.SetPositionAndRotation(position, rotation);
    obj.OnTakenFromPool();
    return (T)obj;
}

// 이후: Projectile.cs
protected override void OnSpawned()
{
    hasHit = false;
}
```

## 그 밖의 구현

제목을 누르면 내용이 펼쳐집니다.

<details>
<summary><b>색 변신과 색별 데이터 (Enum, ScriptableObject)</b></summary>

- **문제**: 변신하면 공격, 스킬, UI, 애니메이션이 함께 바뀌어야 하는데 일부만 바뀌는 버그가 QA마다 5건 이상 나옴
- **원인**: 시스템마다 현재 색을 서로 다른 변수로 판단해, 바뀌는 시점이 어긋남
- **과정**: 현재 색을 `AnimatorConverter`의 Enum 하나로만 관리함. 이후 색마다 다른 값도 ScriptableObject 에셋으로 옮김
- **결과**: 색이 어긋나는 버그 0건. 색을 추가하는 시간이 하루 이상에서 반나절로 줄어듦. 값 조정은 Inspector에서 끝남

```csharp
// AnimatorConverter.cs
void ApplyState(PlayerState state)
{
    currentMode = FindMode(state);

    animator.runtimeAnimatorController = currentMode.animator;
    animator.SetInteger("CurrentMode", (int)state);
    spriteRenderer.material = currentMode.emissionMaterial;
    trail.material = currentMode.trailMaterial;
    // ...
}
```

</details>

<details>
<summary><b>색별 스킬 쿨타임 (Dictionary)</b></summary>

- **문제**: 스킬을 쓰지 않을 때도 매 프레임 88바이트씩 메모리를 할당함
- **원인**: 남은 시간을 직접 줄이느라 매 프레임 모든 색을 돌고, 순회 중 값을 바꾸려고 키 목록을 복사함
- **과정**: 남은 시간 대신 다시 쓸 수 있는 시각을 저장함. 필요할 때 현재 시각과 비교만 함
- **결과**: `Update`와 매 프레임 할당이 사라짐

```csharp
// 이전: SkillCoolManager.cs
foreach (var state in currentCooldown.Keys.ToList())
{
    if (currentCooldown[state] > 0f)
        currentCooldown[state] -= deltaTime;
}
```

```csharp
// 이후: SkillCoolManager.cs
public bool CanUseSkill(PlayerState state) => GetRemaining(state) <= 0f;

public void StartCooldown(PlayerState state)
{
    readyTimes[state] = Time.time + GetDuration(state);
}
```

</details>

<details>
<summary><b>퍼플 스킬: 차지 공격</b></summary>

- **문제**: 쿨타임이라 스킬이 나가지 않아도 애니메이션이 재생됨. 차지 단계는 두 곳에서 따로 계산함
- **원인**: 입력 쪽이 스킬의 성공 여부를 모름
- **과정**: 스킬을 쓸 수 있을 때만 시작하게 하고, 단계는 누른 시간으로 `GetChargeLevel`이 계산함
- **결과**: 헛도는 애니메이션이 사라짐. 떼거나 죽을 때 끄는 처리도 `StopCharging` 하나로 모음

```csharp
// PurpleMode.cs
private int GetChargeLevel()
{
    float chargedTime = Time.time - chargeStartTime;
    if (chargedTime >= FullChargeTime) return 2;
    if (chargedTime >= FullChargeTime / 2) return 1;
    return 0;
}
```

</details>

<details>
<summary><b>보스 패턴과 상속</b></summary>

- **패턴 루프**: 코루틴 하나가 이동 → 공격 → 대기 순서를 관리함. 앞 공격이 끝날 때까지 기다린 뒤 다음으로 넘어가 패턴이 겹치지 않음
- **문제**: 옐로 보스를 고쳐도 퍼플 보스에는 반영되지 않음. 복사하다 구체와 번개 효과음도 빠짐
- **원인**: 퍼플 보스가 옐로 보스를 상속하면서도 패턴 루프를 통째로 복사해 재정의함
- **과정**: 부모에 값만 바꿀 자리를 `virtual`로 열고, 퍼플은 다른 값과 다른 패턴만 재정의함
- **결과**: `PurpleBossCombat` 423줄 → 135줄. 빠졌던 효과음도 다시 나옴

```csharp
// YellowBossCombat.cs
protected virtual float SpineInterval => 0.5f;

// PurpleBossCombat.cs
protected override float SpineInterval => 0.3f;
```

</details>

<details>
<summary><b>지면 판정과 발판 내려가기</b></summary>

- **문제**: 발판을 아래에서 통과하는 중에도 땅에 닿은 것으로 처리됨
- **원인**: 통과 중이면 false로 정해 놓고, 같은 프레임에 한 번 더 검사하면서 결과를 덮어씀
- **과정**: 검사를 한 번만 하고, 발판인지와 위로 가는 중인지를 함께 따져 결과를 하나로 정함
- **결과**: 발판 통과 판정이 제대로 동작함. 검사 횟수도 프레임당 2번 → 1번
- **발판 내려가기**: 발판 콜라이더를 끄면 위에 있던 몹까지 떨어지므로, 플레이어와 그 발판 사이의 충돌만 0.3초 무시함

```csharp
// PlayerController.cs
Collider2D ground = CheckGrounded().collider;
bool isBoard = ground != null && (platformLayer & (1 << ground.gameObject.layer)) != 0;
bool isPassingBoard = isBoard && rigid.linearVelocityY > 0.01f;
bool isGrounded = ground != null && !isPassingBoard;
```

</details>

<details>
<summary><b>일반 몹 AI (상속, 재정의)</b></summary>

- **문제**: 근접 몹의 이동 버그를 고쳐도 궁수에는 그대로 남음
- **원인**: 궁수가 `Enemy`를 상속하면서도 `Move`를 통째로 복사함. 실제로 다른 것은 추적 속도뿐
- **과정**: 이동 순서는 부모에만 두고 추적 속도만 재정의하게 함. 방향은 문자열 대신 -1, 0, 1로 바꿈
- **결과**: 몹 스크립트 5개 1,011줄 → 626줄

```csharp
// Enemy.cs
float speed = isTracing ? ChaseSpeed : enemySpeed;
rigid.MovePosition(rigid.position + Vector2.right * (direction * speed * Time.fixedDeltaTime));

// Enemy_Archer.cs: 사거리에 들어오면 멈춰 서서 쏜다
protected override float ChaseSpeed => playerInRange ? 0f : walkToTargetSpeed;
```

</details>

<details>
<summary><b>체력, 포션 UI (이벤트)</b></summary>

- **문제**: 체력이 그대로여도 매 프레임 바를 다시 그림
- **원인**: UI가 값이 바뀐 때를 몰라 계속 확인함. 포션 사용 규칙까지 `UIManager`가 맡음
- **과정**: 값이 바뀌는 순간 이벤트로 알리고 UI는 표시만 함. 포션 규칙은 `PotionBag`으로 옮김
- **결과**: `UIManager` 432줄 → 282줄. 메뉴를 연 채 F를 누르면 일시정지가 풀리던 버그 수정

```csharp
// PlayerCombat.cs
private set
{
    if (_currentHP == value) return;
    _currentHP = value;
    HPChanged?.Invoke();
}

// UIManager.cs
playerCombat.HPChanged += HPUIUpdate;
```

</details>

<details>
<summary><b>효과음 (AudioSource 재사용)</b></summary>

- **문제**: 소리를 낼 때마다 오브젝트를 새로 만들고, 소리가 끝나면 파괴함
- **과정**: 시작할 때 AudioSource 32개를 만들어 돌려 씀. 모두 쓰는 중이면 가장 먼저 시작한 소리를 교체함
- **결과**: 효과음을 재생할 때 생성하는 오브젝트 0개

```csharp
// SoundManager.cs
private int FindSfxChannel()
{
    int oldest = 0;
    for (int i = 0; i < SfxChannelCount; i++)
    {
        if (!sfxChannels[i].isPlaying) return i;
        if (sfxStartTimes[i] < sfxStartTimes[oldest]) oldest = i;
    }
    return oldest;
}
```

</details>

## 폴더 구조

```
Assets/_Project/Scripts
├─ Player    이동, 전투, 색 변신, 쿨타임
│  └─ Modes  색별 전투 클래스와 데이터
├─ Combat    IDamageable, 피격 처리, 적 투사체
├─ Enemy     일반 몹
├─ Boss      보스 4종과 공통 코드
├─ Pool      오브젝트 풀
├─ Core      게임 진행, 포션, 싱글톤, 씬 이동
├─ UI        체력, 포션, 설정 화면
├─ NPC       대화
├─ Stage     포탈, 구역 판정
├─ Camera    카메라 이동과 흔들림
└─ Audio     배경음, 효과음
```

## 조작 방법

| 입력 | 동작 |
| --- | --- |
| A / D | 좌우 이동 |
| Space | 점프 |
| S + Space | 발판 아래로 내려가기 |
| Left Shift | 대시 |
| 마우스 좌클릭 | 기본 공격 |
| 마우스 우클릭 | 스킬 (퍼플은 누르고 있으면 차지) |
| Q / E | 왼쪽 / 오른쪽 색으로 변신 |
| R | 포션 사용 |
| F | 대화, 상호작용 |
| Esc | 메뉴 |
