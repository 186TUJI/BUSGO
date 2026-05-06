Shader "BusGo/3D/Vehicle"
{
    Properties
    {
        _ObjectColor ("Main Color", Color) = (1,1,1,1)
        _MainTex ("Base Texture", 2D) = "white" {}
        [NoScaleOffset] _SupTex ("Support Texture", 2D) = "white" {}
        _RampTex ("Ramp Texture", 2D) = "white" {}
        _HSVShift ("HSV Offset", Vector) = (0,0,0,0)
        _EmissionColor ("Emission Color", Color) = (0,0,0,0)
        _EmissionStrength ("Emission Strength", Float) = 0
        _Specular ("Specular Color", Color) = (1,1,1,1)
        _Glossiness ("Glossiness", Range(0, 1)) = 0.5
        _Ambient ("Ambient Color", Color) = (0.2,0.2,0.2,1)
        _LightDir ("Recovered Light Direction", Vector) = (0.40,0.75,0.52,0)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 150

        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Cull Back
            ZWrite On

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _SupTex;
            float4 _MainTex_ST;
            float4 _ObjectColor;
            float4 _HSVShift;
            float4 _EmissionColor;
            float _EmissionStrength;
            float4 _Specular;
            float _Glossiness;
            float4 _Ambient;
            float4 _LightDir;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uvMain : TEXCOORD0;
                float2 uvSupport : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float3 worldPos : TEXCOORD3;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uvMain = TRANSFORM_TEX(v.uv, _MainTex);
                o.uvSupport = TRANSFORM_TEX(v.uv, _MainTex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float3 RgbToHsv(float3 c)
            {
                float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
                float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
                float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));
                float d = q.x - min(q.w, q.y);
                float e = 1.0e-10;
                return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
            }

            float3 HsvToRgb(float3 c)
            {
                float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
                float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
                return c.z * lerp(K.xxx, saturate(p - K.xxx), c.y);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float4 baseColor = tex2D(_MainTex, i.uvMain);
                float4 supportSample = tex2D(_SupTex, i.uvSupport);
                float3 support = supportSample.rgb;
                float4 objectColor = _ObjectColor;
                objectColor.a = max(objectColor.a, 1.0);

                float3 hsv = RgbToHsv(objectColor.rgb);
                hsv.x = frac(hsv.x + _HSVShift.x * 0.02);
                hsv.y = saturate(hsv.y + _HSVShift.y * 0.02);
                hsv.z = saturate(hsv.z + _HSVShift.z * 0.01);

                float supportAlpha = saturate(supportSample.a);
                float supportMax = max(support.r, max(support.g, support.b));
                float supportMin = min(support.r, min(support.g, support.b));
                float grayscaleSupport = 1.0 - step(0.04, supportMax - supportMin);
                float supportCoverage = saturate(max(supportAlpha, supportMax));
                float vehiclePaintMask = saturate(support.r * (1.0 - support.g) * supportCoverage);
                float vehicleGlassMask = saturate(support.b * (1.0 - support.r) * (1.0 - support.g) * supportCoverage);
                float vehicleTrimMask = saturate(support.g * (1.0 - support.r) * (1.0 - support.b) * supportCoverage);
                float rolePaintMask = saturate(supportMax * supportAlpha);
                float paintMask = lerp(vehiclePaintMask, rolePaintMask, grayscaleSupport);
                float glassMask = lerp(vehicleGlassMask, 0.0, grayscaleSupport);
                float trimMask = lerp(vehicleTrimMask, 0.0, grayscaleSupport);
                float bakedLight = saturate(dot(baseColor.rgb, float3(0.299, 0.587, 0.114)));
                float detailLight = lerp(0.52, 1.22, bakedLight);
                float3 shiftedObjectColor = HsvToRgb(hsv);
                float3 paintColor = shiftedObjectColor * detailLight;
                float3 glassColor = lerp(baseColor.rgb, baseColor.rgb * float3(0.55, 0.82, 1.18), glassMask);
                float3 trimColor = lerp(glassColor, baseColor.rgb * 0.58, trimMask);
                float3 color = lerp(trimColor, paintColor, paintMask);
                float3 normal = normalize(i.normal);
                float3 lightVector = _LightDir.xyz;
                float3 lightDir = normalize(lerp(float3(0.40, 0.75, 0.52), lightVector, step(0.0001, dot(lightVector, lightVector))));
                float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos);
                float3 halfDir = normalize(lightDir + viewDir);
                float ndotl = saturate(dot(normal, lightDir));
                float specPower = lerp(8.0, 96.0, saturate(_Glossiness));
                float specMask = saturate(paintMask * 0.55 + glassMask * 0.9 + trimMask * 0.25);
                float spec = pow(saturate(dot(normal, halfDir)), specPower) * saturate(_Glossiness + 0.08) * specMask;
                color *= lerp(_Ambient.rgb, float3(1.0, 1.0, 1.0), ndotl * 0.28 + 0.72);
                color += _Specular.rgb * spec;
                color += _EmissionColor.rgb * _EmissionStrength;
                return float4(color, baseColor.a);
            }
            ENDCG
        }
    }

    Fallback "Diffuse"
}
