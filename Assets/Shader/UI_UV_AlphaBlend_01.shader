Shader "UI/UV_AlphaBlend_01"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Texture ("Texture", 2D) = "white" {}
        _Mask ("Mask", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
        _texture_u ("texture_u", Float) = 0
        _texture_v ("texture_v", Float) = 0
        _mask_u ("mask_u", Float) = 0
        _mask_v ("mask_v", Float) = 0
        _q ("q", Float) = 1
        _t ("t", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _cullmode ("cullmode", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull [_cullmode]
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile __ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 textureUv : TEXCOORD1;
                float2 maskUv : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _Texture;
            float4 _Texture_ST;
            sampler2D _Mask;
            float4 _Mask_ST;
            fixed4 _Color;
            fixed4 _TintColor;
            float _texture_u;
            float _texture_v;
            float _mask_u;
            float _mask_v;
            float _q;
            float _t;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.textureUv = TRANSFORM_TEX(v.texcoord, _Texture) + _Time.y * float2(_texture_u, _texture_v);
                o.maskUv = TRANSFORM_TEX(v.texcoord, _Mask) + _Time.y * float2(_mask_u, _mask_v);
                o.color = v.color * _Color * _TintColor * 2.0;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 mainSample = tex2D(_MainTex, i.texcoord);
                fixed4 textureSample = tex2D(_Texture, i.textureUv);
                fixed4 maskSample = tex2D(_Mask, i.maskUv);
                fixed maskAlpha = max(maskSample.a, maskSample.r);
                fixed4 col = textureSample * mainSample * i.color;
                col.rgb *= _t;
                col.a *= saturate(maskAlpha * _q);
                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif
                return col;
            }
            ENDCG
        }
    }
}
