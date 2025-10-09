Shader "Custom/ColorRevealShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {} // Main texture
        _RevealAmount ("Reveal Amount", Range(0, 1)) = 0 // Percentage of color revealed
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
            };

            sampler2D _MainTex;
            float _RevealAmount; // Controls how much of the color is revealed

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 originalColor = tex2D(_MainTex, i.uv); // Get the original texture color

                // Convert to grayscale using standard luminance calculation
                float grayscale = dot(originalColor.rgb, float3(0.3, 0.59, 0.11));

                // Blend between grayscale and full color based on _RevealAmount
                fixed3 finalColor = lerp(float3(grayscale, grayscale, grayscale), originalColor.rgb, _RevealAmount);

                return fixed4(finalColor, originalColor.a);
            }
            ENDCG
        }
    }
}
