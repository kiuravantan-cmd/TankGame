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

                // 0除算を避けるため、周期に下限を設ける。
                float period = max(_DashPeriod, 0.0001);

                // 正の速度では、線の始点から終点へ模様が流れる。
                float shiftedU = input.uv.x - _Time.y * _ScrollSpeed;

                // 0以上1未満の値を繰り返す。
                float phase = frac(shiftedU / period);

                // 表示割合以下の部分を線、それ以外を隙間にする。
                float dashMask = step(phase, saturate(_DashRatio));

                // 単色なら常に表示し、破線ならマスクを適用する。
                float visibility = lerp(1.0, dashMask, saturate(_UseDashes));

                color.a *= visibility;

                // 隙間など、透明な部分は描画しない。
                clip(color.a - 0.001h);

                return color;
            }

            ENDHLSL
        }
    }

    FallBack Off
}
