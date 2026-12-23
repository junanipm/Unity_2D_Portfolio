using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlueMode : CombatMode
{
    private const float DashDistance = 3f;
    private const float DashSpeed = 150f;
    private const float WallCheckDistance = 0.7f;
    private const float HitHeight = 3f;

    private readonly Rigidbody2D rigid;
    private readonly CapsuleCollider2D capsule;

    public BlueMode(PlayerCombat player) : base(player)
    {
        rigid = player.GetComponent<Rigidbody2D>();
        capsule = player.GetComponent<CapsuleCollider2D>();
    }

    public override void OnSkillPressed()
    {
        if (player.TryUseSkill(PlayerState.Blue)) player.StartCoroutine(Slash());
    }

    private IEnumerator Slash()
    {
        Vector2 direction = new Vector2(controller.lastMoveDirc, 0).normalized;
        Vector2 startPosition = player.transform.position;
        float originalDrag = rigid.linearDamping;

        // 준비
        player.isSkillUsing = true;
        controller.isDashing = true;
        player.gameObject.layer = 9;
        player.transform.rotation = Quaternion.identity;
        rigid.linearVelocity = Vector2.zero;
        rigid.gravityScale = 0;
        rigid.linearDamping = 0;
        player.anim.SetTrigger("Skill");
        yield return Wait.Seconds(0.2f);

        // 돌진
        rigid.linearVelocity = direction * DashSpeed;
        float movedDistance = 0f;
        while (movedDistance < DashDistance)
        {
            movedDistance = Vector2.Distance(startPosition, player.transform.position);
            if (IsWallAhead(direction)) break;
            yield return null;
        }

        rigid.linearVelocity = Vector2.zero;
        Vector2 endPosition = player.transform.position;
        yield return Wait.Seconds(0.3f);

        // 지나온 길에 있는 적 공격
        rigid.gravityScale = player.originalGravity;
        rigid.linearDamping = originalDrag;
        HitEnemiesBetween(startPosition, endPosition);

        // 마무리
        controller.isDashing = false;
        yield return Wait.Seconds(0.5f);
        player.SetLayer();
        player.isSkillUsing = false;
    }

    private bool IsWallAhead(Vector2 direction)
    {
        Vector2 origin = (Vector2)player.transform.position + capsule.offset;
        Vector2 size = new Vector2(capsule.size.x, 0.8f);
        int wallLayers = LayerMask.GetMask("Wall", "Platform", "Board");

        return Physics2D.BoxCast(origin, size, 0f, direction, WallCheckDistance, wallLayers).collider != null;
    }

    private void HitEnemiesBetween(Vector2 start, Vector2 end)
    {
        Vector2 center = (start + end) / 2f;
        Vector2 size = new Vector2(Vector2.Distance(start, end), HitHeight);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0, LayerMask.GetMask("Enemy"));

        // 콜라이더가 여러 개인 적도 한 번만 맞게 한다
        var targets = new HashSet<IDamageable>();
        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target) && target.IsValidTarget())
                targets.Add(target);
        }

        foreach (IDamageable target in targets)
        {
            HitUtility.Hit(target, new DamageInfo(player.attackPower * 2, 3f, player.transform.position), player.strikeEffect);
            HitUtility.SpawnEffect(player.slashEffect, target.Position, 0.5f);
            SoundManager.Instance.SFXPlay("hit", player.blueSkillHit);
        }
    }
}