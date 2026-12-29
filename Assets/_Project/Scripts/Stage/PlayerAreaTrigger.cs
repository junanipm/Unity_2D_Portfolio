using UnityEngine;

// 플레이어가 triggerX를 지나면 OnPlayerEnter를 한 번 부른다
public abstract class PlayerAreaTrigger : MonoBehaviour
{
    [SerializeField] private float triggerX;

    protected PlayerController playerController;
    private bool entered;

    protected virtual void Awake()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    protected virtual void Update()
    {
        if (entered || playerController.transform.position.x < triggerX) return;

        entered = true;
        OnPlayerEnter();
    }

    protected abstract void OnPlayerEnter();

    // Scene 뷰에 기준선을 그린다
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(triggerX, -20f), new Vector3(triggerX, 20f));
    }
}
