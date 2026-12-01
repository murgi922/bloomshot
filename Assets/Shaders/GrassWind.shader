
Shader "Bloomshot/GrassWind"
{
    Properties
    {
        _MainTex ("Grass Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _WindStrength ("Wind Strength", Range(0, 0.5)) = 0.08
        _WindSpeed ("Wind Speed", Range(0, 5)) = 1.5
        _WindScale ("Wind Noise Scale", Range(0.1, 10)) = 1.5

        _InteractionRadius ("Interaction Radius", Range(0.1, 5)) = 1.5
        _InteractionStrength ("Interaction Strength", Range(0, 2)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            float _WindStrength;
            float _WindSpeed;
            float _WindScale;

            float _InteractionRadius;
            float _InteractionStrength;

            float4 _PlayerPosition;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            // Random noise
            float hash(float2 p)
            {
                return frac(
                    sin(dot(p, float2(127.1, 311.7)))
                    * 43758.5453
                );
            }

            // Smooth procedural noise
            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);

                f = f * f * (3.0 - 2.0 * f);

                float a = hash(i);
                float b = hash(i + float2(1, 0));
                float c = hash(i + float2(0, 1));
                float d = hash(i + float2(1, 1));

                return lerp(
                    lerp(a, b, f.x),
                    lerp(c, d, f.x),
                    f.y
                );
            }

            // Vertex shader
            v2f vert(appdata v)
            {
                v2f o;

                float3 worldPos = mul(
                    unity_ObjectToWorld,
                    v.vertex
                ).xyz;

                float time = _Time.y * _WindSpeed;

                // Wind movement
                float n = noise(
                    worldPos.xy * _WindScale +
                    float2(time * 0.3, time * 0.15)
                );

                float wave = sin(
                    time +
                    worldPos.x * 0.8 +
                    worldPos.y * 0.4
                );

                float wind = wave * 0.7 + (n - 0.5) * 0.6;

                // Top moves more than bottom
                float bend = pow(saturate(v.uv.y), 2.0);

                // Player interaction
                float2 away = worldPos.xy - _PlayerPosition.xy;

                float distanceToPlayer = length(away);

                float influence = 1.0 - smoothstep(
                    0.0,
                    _InteractionRadius,
                    distanceToPlayer
                );

                float2 pushDirection = normalize(
                    away + float2(0.001, 0.001)
                );

                float2 push = pushDirection *
                    influence *
                    _InteractionStrength *
                    bend;

                // Apply wind and player interaction
                worldPos.x += wind * _WindStrength * bend;

                worldPos.xy += push;

                // Convert back to local coordinates
                v.vertex = mul(
                    unity_WorldToObject,
                    float4(worldPos, 1.0)
                );

                o.vertex = UnityObjectToClipPos(v.vertex);

                o.uv = TRANSFORM_TEX(v.uv, _MainTex);

                o.color = v.color * _Color;

                return o;
            }

            // Fragment shader
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);

                return tex * i.color;
            }

            ENDCG
        }
    }

    FallBack "Transparent/VertexLit"
}
