Shader "Se7en/GradientSkybox"
{
    Properties
    {
        _TopColor ("Zenith Color (Trời cao)", Color) = (0.106, 0.165, 0.290, 1)
        _HorizonColor ("Horizon Color (Chân trời)", Color) = (0.949, 0.651, 0.353, 1)
        _BottomColor ("Ground Color (Đáy)", Color) = (0.075, 0.098, 0.145, 1)
        _HorizonPower ("Horizon Sharpness", Range(0.2, 6.0)) = 2.2
        _Exposure ("Exposure", Range(0.2, 1.5)) = 1.02
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _HorizonColor;
            fixed4 _BottomColor;
            half _HorizonPower;
            half _Exposure;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float y = normalize(i.dir).y;
                fixed3 col;
                if (y >= 0.0)
                {
                    float t = pow(saturate(y * 2.2), 1.0 / _HorizonPower);
                    col = lerp(_HorizonColor.rgb, _TopColor.rgb, t);
                }
                else
                {
                    float t = pow(saturate(-y * 3.0), 0.75);
                    col = lerp(_HorizonColor.rgb, _BottomColor.rgb, t);
                }
                return fixed4(col * _Exposure, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
