Shader "Custom/RestoreColour"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ColorToKeep1 ("Color to Keep 1", Color) = (1, 1, 1, 1) // The first color to reveal
        _ColorToKeep2 ("Color to Keep 2", Color) = (1, 1, 1, 1) // The second color to reveal
        _ColorToKeep3 ("Color to Keep 3", Color) = (1, 1, 1, 1) // The third color to reveal
        _ColorToKeep4 ("Color to Keep 4", Color) = (1, 1, 1, 1) // The fourth color to reveal
        _ColorToKeep5 ("Color to Keep 5", Color) = (1, 1, 1, 1) // The fifth color to reveal
        _ShowColor ("Show Color", Range(0, 1)) = 0             // 0 is grayscale, 1 is color
        _Tolerance ("Tolerance", Range(0.01, 1.0)) = 0.1       // Tolerance for color matching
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

            sampler2D _MainTex;
            float4 _ColorToKeep1;
            float4 _ColorToKeep2;
            float4 _ColorToKeep3;
            float4 _ColorToKeep4;
            float4 _ColorToKeep5;
            float _ShowColor;
            float _Tolerance;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float distance(float3 colorA, float3 colorB) {
                return length(colorA - colorB);
            }

            bool isCloseToColor(float3 pixelColor, float4 colorToKeep, float tolerance)
            {
                return distance(pixelColor, colorToKeep.rgb) < tolerance;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float4 texColor = tex2D(_MainTex, i.uv);

                // Convert the pixel to grayscale
                float gray = dot(texColor.rgb, float3(0.3, 0.59, 0.11));

                if (_ShowColor == 0)
                {
                    // Return grayscale if color reveal is not active
                    return float4(gray, gray, gray, texColor.a);
                }
                else
                {
                    // Check if the pixel is close to any of the colors to keep
                    if (isCloseToColor(texColor.rgb, _ColorToKeep1, _Tolerance) ||
                        isCloseToColor(texColor.rgb, _ColorToKeep2, _Tolerance) ||
                        isCloseToColor(texColor.rgb, _ColorToKeep3, _Tolerance) ||
                        isCloseToColor(texColor.rgb, _ColorToKeep4, _Tolerance) ||
                        isCloseToColor(texColor.rgb, _ColorToKeep5, _Tolerance))
                    {
                        return texColor; // Show the original color
                    }
                    else
                    {
                        return float4(gray, gray, gray, texColor.a); // Show grayscale
                    }
                }
            }
            ENDCG
        }
    }
}
