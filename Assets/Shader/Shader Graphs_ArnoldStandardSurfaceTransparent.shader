Shader "Shader Graphs/ArnoldStandardSurfaceTransparent"
{
	Properties
	{
		_BASE_COLOR ("BaseColor", Color) = (1,1,1,1)
		[NoScaleOffset] _BASE_COLOR_MAP ("BaseColorMap", 2D) = "white" {}
		_METALNESS ("Metalness", Float) = 0
		[NoScaleOffset] _METALNESS_MAP ("MetalnessMap", 2D) = "white" {}
		_SPECULAR_COLOR ("SpecularColor", Color) = (1,1,1,1)
		[NoScaleOffset] _SPECULAR_COLOR_MAP ("SpecularColorMap", 2D) = "white" {}
		_SPECULAR_ROUGHNESS ("SpecularRoughness", Float) = 0.4
		[NoScaleOffset] _SPECULAR_ROUGHNESS_MAP ("SpecularRoughnessMap", 2D) = "white" {}
		_SPECULAR_IOR ("SpecularIOR", Float) = 1.5
		[NoScaleOffset] _SPECULAR_IOR_MAP ("SpecularIORMap", 2D) = "white" {}
		_EMISSION_COLOR ("EmissionColor", Color) = (0,0,0,0)
		[NoScaleOffset] _EMISSION_COLOR_MAP ("EmissionColorMap", 2D) = "white" {}
		[NoScaleOffset] [Normal] _NORMAL_MAP ("NormalMap", 2D) = "bump" {}
		_OPACITY ("Opacity", Range(0, 1)) = 1
		[NoScaleOffset] _OPACITY_MAP ("OpacityMap", 2D) = "white" {}
	}

	SubShader
	{
		Tags { "Queue"="Geometry" "RenderType"="Opaque" }
		Cull Back
		ZWrite On

		Pass
		{
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "Lighting.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 worldNormal : TEXCOORD1;
			};

			sampler2D _BASE_COLOR_MAP;
			fixed4 _BASE_COLOR;
			fixed4 _EMISSION_COLOR;
			float _OPACITY;
			float _METALNESS;
			float _SPECULAR_ROUGHNESS;

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 tex = tex2D(_BASE_COLOR_MAP, i.uv);
				fixed4 albedo = tex * _BASE_COLOR;
				float3 n = normalize(i.worldNormal);
				float ndotl = saturate(dot(n, normalize(_WorldSpaceLightPos0.xyz)));
				fixed3 lit = albedo.rgb * (0.35 + 0.65 * ndotl) * _LightColor0.rgb;
				lit += _EMISSION_COLOR.rgb;
				return fixed4(lit, albedo.a * _OPACITY);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
