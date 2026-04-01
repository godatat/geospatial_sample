Shader "Custom/ARShadowReceiver"
{
    SubShader
    {
        Tags { "Queue" = "Geometry-1" "RenderType" = "Opaque" }
        Pass
        {
            // 色は書き込まず深度だけ描画
            ColorMask 0
            ZWrite On
            ZTest LEqual
        }
    }
}