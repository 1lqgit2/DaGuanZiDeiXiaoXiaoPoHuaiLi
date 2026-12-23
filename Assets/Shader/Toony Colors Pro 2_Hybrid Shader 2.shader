Shader "Toony Colors Pro 2/Hybrid Shader 2"
{
	Properties
	{
		[Enum(Front, 2, Back, 1, Both, 0)] _Cull ("Render Face", Float) = 2
		_ZWrite ("Depth Write", Float) = 1
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_BaseColor ("Color", Color) = (1,1,1,1)
		_BaseMap ("Albedo", 2D) = "white" {}
		_HColor ("Highlight Color", Color) = (1,1,1,1)
		_SColor ("Shadow Color", Color) = (0.2,0.2,0.2,1)
		_RampThreshold ("Threshold", Range(0.01, 1)) = 0.75
		_RampSmoothing ("Smoothing", Range(0, 1)) = 0.1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpScale ("Scale", Range(-1, 1)) = 1
		_SpecularColor ("Specular Color", Color) = (0.75,0.75,0.75,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_EmissionColor ("Emission Color", Color) = (0,0,0,1)
		_RimColor ("Rim Color", Color) = (0.8,0.8,0.8,0.5)
		_RimMin ("Rim Min", Range(0, 2)) = 0.5
		_RimMax ("Rim Max", Range(0, 2)) = 1
		_MatCapTex ("MatCap", 2D) = "black" {}
		_MatCapColor ("MatCap Color", Color) = (1,1,1,1)
		_OutlineColor ("Outline Color", Color) = (0,0,0,1)
		_OutlineWidth ("Outline Width", Range(0, 10)) = 1
	}

	SubShader
	{
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Cull [_Cull]
		ZWrite [_ZWrite]

		Pass
		{
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fwdbase
			#include "UnityCG.cginc"
			#include "Lighting.cginc"
			#include "AutoLight.cginc"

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
				float3 worldPos : TEXCOORD2;
				SHADOW_COORDS(3)
			};

			sampler2D _BaseMap;
			float4 _BaseMap_ST;
			fixed4 _BaseColor;
			fixed4 _HColor;
			fixed4 _SColor;
			float _RampThreshold;
			float _RampSmoothing;
			fixed4 _RimColor;
			float _RimMin;
			float _RimMax;
			fixed4 _EmissionColor;

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
				o.worldNormal = UnityObjectToWorldNormal(v.normal);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				TRANSFER_SHADOW(o);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 albedo = tex2D(_BaseMap, i.uv) * _BaseColor;
				float3 n = normalize(i.worldNormal);
				float3 l = normalize(_WorldSpaceLightPos0.xyz);
				float ndotl = saturate(dot(n, l));

				float ramp = smoothstep(_RampThreshold - _RampSmoothing, _RampThreshold + _RampSmoothing, ndotl);
				fixed3 lightCol = lerp(_SColor.rgb, _HColor.rgb, ramp) * _LightColor0.rgb;
				fixed3 ambient = ShadeSH9(float4(n, 1));

				float3 viewDir = normalize(_WorldSpaceCameraPos - i.worldPos);
				float rim = 1.0 - saturate(dot(viewDir, n));
				rim = smoothstep(_RimMin, max(_RimMax, 0.001), rim);

				fixed3 col = albedo.rgb * (ambient + lightCol);
				col += _RimColor.rgb * rim * 0.25;
				col += _EmissionColor.rgb;
				return fixed4(col, albedo.a);
			}
			ENDCG
		}
	}
	Fallback "Diffuse"
}
