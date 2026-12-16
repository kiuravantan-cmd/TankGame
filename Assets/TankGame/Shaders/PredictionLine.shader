Shader "TankGame/PredictionLine"
{
    Properties
    {
        // 線の色と透明度。
        [MainColor] _BaseColor("Line Color", Color) = (0.3, 0.85, 1, 1)


        // 0なら単色、1なら破線。
        [ToggleUI] _UseDashes("Use Dashes", Float) = 0

        // 線と隙間を合わせた1周期の長さ。
        _DashPeriod("Dash Period", Range(0.05, 5)) = 1

        // 1周期のうち、線を表示する割合。
        _DashRatio("Dash Ratio", Range(0, 1)) = 0.6

        // 模様の移動速度。0なら停止、負数なら逆方向
        _ScrollSpeed("Scroll Speed", Range(-5, 5)) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "PredictionLine"

            Tags
            {
                "LightMode" = "SRPDefaultUnlit"
            }

            // 半透明で描画する。
            Blend SrcAlpha OneMinusSrcAlpha

            // 奥行き情報を書き換えない。
            ZWrite Off

            // 手前の壁などに隠れるようにする。
            ZTest LEqual

            // 線を両面から表示する。
            Cull Off

            HLSLPROGRAM

            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // マテリアルごとの設定。
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _UseDashes;
                float _DashPeriod;
                float _DashRatio;
                float _ScrollSpeed;
            CBUFFER_END

            // LineRendererから受ける頂点情報。
            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            // 頂点処理からピクセル処理へ渡す情報。
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : TEXCOORD1;
            };

            // 頂点を画面へ表示する座標に変換する。
            // input:LineRendererの頂点座標。
            Varyings Vert(Attributes input)
            {
                Varyings output;

                output.positionCS = TransformObjectToHClip(input.positionOS);

                output.uv = input.uv;
                output.color = input.color;

                return output;
            }

            // 線の色と、破線の表示部分を決める。
            // input：頂点処理から補間された情報。
            half4 Frag(Varyings input) : SV_Target
            {
                // マテリアル色とLineRendererの頂点色を掛ける。
                half4 color = _BaseColor * input.color;

                // TODO[実装06-A] UVから周期と表示割合を使って破線を作る。
                // TODO[実装06-B] 時間と速度を使い、破線の模様を流す。
                // _UseDashesが0なら単色、1なら破線になるよう、透明度へ反映する。
                // 開始用：すべてのマテリアルを単色で表示する。

                // 隙間など、透明な部分は描画しない。
                clip(color.a - 0.001h);

                return color;
            }

            ENDHLSL
        }
    }

    FallBack Off
}
