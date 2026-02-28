using UnityEngine;

public class Enemy : MonoBehaviour
{
    public void TakeDamage(int damage)
    {
        //[cite_start]
        // 企画書：敵を倒すとコインがドロップする [cite: 13]
        // ここでコイン生成などのエフェクトを出す
        Debug.Log("敵を撃破！Qリセット可能状態へ");
        Destroy(gameObject);
    }
}