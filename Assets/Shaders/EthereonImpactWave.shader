Shader "Ethereon/ImpactWave"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float2 _WaveCenter;
            float _WaveTime;
            float _WaveStrength;

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float2 delta = uv - _WaveCenter;
                float dist = length(delta);

                float ring = sin(dist * 40.0 - _WaveTime * 20.0) * 0.5 + 0.5;
                float falloff = saturate(1.0 - dist * 1.5) * saturate(_WaveTime);
                float distortion = ring * falloff * _WaveStrength * 0.02;

                float2 distortedUv = uv + normalize(delta + 0.0001) * distortion;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, distortedUv);
                return color;
            }
            ENDHLSL
        }
    }
}
