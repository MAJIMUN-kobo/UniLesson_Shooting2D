using UnityEngine;

/// <summary>
/// 通常弾の制御クラス
/// -----------------------------------
/// - 直線移動
/// - 画面外で破棄
/// </summary>
public class NormalBullet : BaseBullet
{
    protected override void Update()
    {
        // === 画面外に出たら破棄する
        if(OutOfScreenCheck())
        {
            OnDead();
        }

        // === 基底クラスのUpdateを実行する
        base.Update();
    }
}
