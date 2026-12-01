
Shader "Bloomshot/GroundShader"
{
    Properties
    {
        _BaseColor ("Base Grass Color", Color) = (0.25, 0.48, 0.20, 1)
        _PatchColor ("Patch Color", Color) = (0.34, 0.56, 0.25, 1)
        _NoiseScale ("Patch Size", Float) = 3.0
        _Strength ("Variation Strength", Range(0, 1)) = 0.25
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual

            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            fixed4 _BaseColor;
            fixed4 _PatchColor;
            float _NoiseScale;
            float _Strength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 worldPos : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);

                float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldPos = world.xy;

                return o;
            }

            float randomNoise(float2 p)
            {
                return frac(
                    sin(dot(p, float2(127.1, 311.7)))
                    * 43758.5453
                );
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);

                f = f * f * (3.0 - 2.0 * f);
                f = floor(f * 4.0) / 4.0;

                float a = randomNoise(i);
                float b = randomNoise(i + float2(1, 0));
                float c = randomNoise(i + float2(0, 1));
                float d = randomNoise(i + float2(1, 1));

                return lerp(
                    lerp(a, b, f.x),
                    lerp(c, d, f.x),
                    f.y
                );
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float n = noise(i.worldPos * _NoiseScale);

                float variation = step(0.52, n);

                fixed4 color = lerp(
                    _BaseColor,
                    _PatchColor,
                    variation * _Strength
                );

                return color;
            }

            ENDCG
        }
    }
}
