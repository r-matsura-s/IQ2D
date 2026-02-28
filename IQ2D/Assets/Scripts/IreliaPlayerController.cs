using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening; // DOTweenを使用

public class IreliaPlayerController : MonoBehaviour
{
    #region// メンバ定義

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float dashDistance = 3f;
    public float dashDuration = 0.1f;

    [Header("Skill Q Settings")]
    public float qRange = 10f;
    public float qSpeed = 0.08f; // シュンシュン感の鍵（短いほど速い）
    public LayerMask enemyLayer;

    private Vector2 moveInput;
    private Rigidbody2D rb;

    #endregion

    void Awake()
    {
        Debug.Log("On Player Awake");
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. WASD移動
        rb.linearVelocity = moveInput * moveSpeed;

        // 2. 左クリック：通常攻撃（プロト版ではログのみ）
        //if (Mouse.current.leftButton.wasPressedThisFrame) PerformAttack();

        // 3. 右クリック：自由ダッシュ
        //if (Mouse.current.rightButton.wasPressedThisFrame) PerformDash();

        // 4. Qキー：瞬刃（イレリアQ）
        //if (Keyboard.current.qKey.wasPressedThisFrame) PerformSkillQ();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void PerformSkillQ(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // マウス位置に近い敵を探す
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;

            Collider2D hit = Physics2D.OverlapCircle(mousePos, 2f, enemyLayer);

            if (hit != null)
            {
                // シュンッ！と移動
                transform.DOMove(hit.transform.position, qSpeed)
                    .SetEase(Ease.OutQuad)
                    .OnComplete(() => {
                        // 敵に当たった時の処理
                        Enemy enemy = hit.GetComponent<Enemy>();
                        if (enemy != null) enemy.TakeDamage(100); // 即死させてリセットを狙う
                    });
            }
        }
    }

    public void PerformDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector3 dashPos = transform.position + (Vector3)moveInput.normalized * dashDistance;
            transform.DOMove(dashPos, dashDuration);
        }
    }

    public void PerformAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("通常攻撃！");
        }
    }
}