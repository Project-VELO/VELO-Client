Shader "VELO/UIP Rank Sweep"
{
    // 랭크 아이콘 모양을 따라 빛이 흐르는 UI Particle용 셰이더. 쿼드 1장으로 동작한다.
    // 텍스처: R = 글자 마스크, G = 글자 순서, B = 장식(고리/월계수/리본) 마스크, A = 장식 순서
    // 파티클 색: R = 흐름 진행도, G = 전체 점등량, A = 불투명도 -> Color over Lifetime으로 제어
    //   R 0 -> 1 동안 머리가 지나가고 꼬리까지 다 빠져나간다. 파티클 1개로 흐름 + 점등 + 여운을 모두 표현한다.
    // 빛의 색은 파티클이 아니라 _GlowColor에서 바꾼다.
    Properties
    {
        [PerRendererData] _MainTex ("Rank Mask", 2D) = "white" {}
        _GlowColor ("Glow Color", Color) = (1,0.8,0.34,1)
        [Toggle] _Ornament ("Ornament (off = Letter)", Float) = 0
        _Head ("Head Softness", Range(0.01, 0.3)) = 0.06
        _Tail ("Tail Length", Range(0.05, 1.5)) = 0.5
        _CoreColor ("Core Color", Color) = (1,1,1,1)
        _CorePower ("Core Power", Range(0.5, 8)) = 3
        _Additive ("Additive", Range(0, 1)) = 0.35

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float4 localPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _CoreColor;
            fixed4 _GlowColor;
            half _Ornament;
            half _Head;
            half _Tail;
            half _CorePower;
            half _Additive;
            float4 _ClipRect;

            v2f vert (appdata v)
            {
                v2f o;
                o.localPos = v.vertex;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                half4 t = tex2D(_MainTex, i.uv);
                half mask = lerp(t.r, t.b, _Ornament);
                half order = lerp(t.g, t.a, _Ornament);

                // R = 1이면 머리가 끝을 지나고 꼬리도 사라진 상태가 되도록 범위를 넓힌다.
                half d = i.color.r * (1 + _Head + _Tail * 2.5) - order;
                half sweep = saturate(d / _Head + 1) * exp(-max(d, 0) / _Tail);
                sweep *= step(0.004, i.color.r);
                half head = exp(-d * d / (_Head * _Head)) * step(0.004, i.color.r);
                half amount = max(sweep, i.color.g);

                half alpha = saturate(mask * (amount + head * 0.9)) * i.color.a;

                #ifdef UNITY_UI_CLIP_RECT
                alpha *= UnityGet2DClipping(i.localPos.xy, _ClipRect);
                #endif

                half core = saturate(pow(mask, _CorePower) + head * mask) * _CoreColor.a;
                half3 rgb = lerp(_GlowColor.rgb, _CoreColor.rgb, core);
                return fixed4(rgb * alpha, alpha * (1 - _Additive));
            }
            ENDCG
        }
    }
}
