Shader "VELO/UIP Sparkle"
{
    // 텍스처의 밝기(R)를 알파로 쓰는 UI Particle용 셰이더.
    // _Additive 0 = 일반 알파(밝은 패널에서도 색이 보임), 1 = 완전 가산.
    Properties
    {
        [PerRendererData] _MainTex ("Mask (R)", 2D) = "white" {}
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
            #pragma target 2.0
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
                half mask = tex2D(_MainTex, i.uv).r;
                half alpha = mask * i.color.a;

                #ifdef UNITY_UI_CLIP_RECT
                alpha *= UnityGet2DClipping(i.localPos.xy, _ClipRect);
                #endif

                half3 rgb = lerp(i.color.rgb, _CoreColor.rgb, pow(mask, _CorePower) * _CoreColor.a);
                return fixed4(rgb * alpha, alpha * (1 - _Additive));
            }
            ENDCG
        }
    }
}
