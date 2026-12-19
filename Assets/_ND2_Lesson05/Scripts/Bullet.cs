using UnityEngine;

/// <summary>
/// 弾丸クラス
/// --------------------------------------------
/// </summary>
public class Bullet : MonoBehaviour
{
    [Header("* * * Effect Settings * * *")]
    public GameObject hitEffectPrefab;      // 攻撃ヒット時のエフェクトオブジェクト


    void Start()
    {
        
    }


    void Update()
    {
        MakeRaycast();  // 光線の判定を実行
    }


    /// <summary>
    /// 光線による判定を飛ばす
    /// </summary>
    public void MakeRaycast()
    {
        // 自身の座標から光線を出す
        Vector3 rayPoint = transform.position;

        // 飛んでいく方向に向かって光線を出す
        Vector3 rayDirection = GetComponent<Rigidbody>().linearVelocity;

        // 次の座標
        Vector3 nextPosition = GetComponent<Rigidbody>().linearVelocity + transform.position;

        // 光線の距離
        float rayDistance = Vector3.Distance(transform.position, nextPosition) * Time.fixedDeltaTime;
        Debug.Log($"{rayDistance} = {transform.position}, {nextPosition}");

        // Raycastを使って衝突を検知
        bool isHit = Physics.Raycast(rayPoint, -rayDirection, out var hit, rayDistance);
        if (isHit == true)
        {   // もし、衝突を検知したとき...

            if( hit.transform.tag == "Enemy" )
            {
                transform.position = hit.transform.position;
            }
        }

        // 光線の可視化（デバッグ用）
        Debug.DrawRay(rayPoint, rayDirection.normalized * -rayDistance, Color.red);
    }


    /// <summary>
    /// 衝突判定
    /// </summary>
    private void OnTriggerEnter(Collider collision)
    {
        if(collision.transform.tag == "Enemy")
        {
            Debug.Log($"[Bullet.cs] 敵と衝突しました。");

            GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 1f);

            Destroy(gameObject);            // 自身（Bullet）を削除
            Destroy(collision.gameObject);  // 衝突した敵を削除
        }
    }
}
