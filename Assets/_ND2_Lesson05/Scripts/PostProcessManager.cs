using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// ポストプロセス（カメラフィルター）を自動調整する
/// ---------------------------------------------------
/// ■　Vignnete 設定
/// - intensity の調整
/// </summary>
public class PostProcessManager : MonoBehaviour
{
    // Volumeコンポーネントの設定
    [SerializeField] private Volume _volume;

    // ビネットエフェクト
    private Vignette _vignette;

    // カラーアジャストメント
    private ColorAdjustments _colorAdjustment;


    void Awake()
    {
        if(_volume == null)
        {
            Debug.LogError($"_volume が設定されていません。");
            return;     // エラー文を出して終了。
        }

        // ビネットエフェクトの設定を取得
        _volume.profile.TryGet(out _vignette);
    }


    public void SetVignetteIntensity(float value)
    {
        if(_vignette == null)
        {
            Debug.LogError($"Vignetteの設定が存在しません。");
            return;     // エラー文を出して終了。
        }

        // ビネットの強度を変更する
        _vignette.intensity.value = value;
    }



    void Start()
    {
        
    }


    void Update()
    {
        
    }
}
