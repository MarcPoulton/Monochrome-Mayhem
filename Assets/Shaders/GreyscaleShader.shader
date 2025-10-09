Shader "Custom/GreyscaleShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _GreyscaleAmount ("Greyscale Amount", Range(0, 1)) = 1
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

            sampler2D _MainTex;
            float _GreyscaleAmount;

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

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float4 color = tex2D(_MainTex, i.uv);
                float greyscale = dot(color.rgb, float3(0.3, 0.59, 0.11));
                color.rgb = lerp(color.rgb, float3(greyscale, greyscale, greyscale), _GreyscaleAmount);
                return color;
            }
            ENDCG
        }
    }
}

