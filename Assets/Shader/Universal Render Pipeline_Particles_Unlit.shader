Shader "Universal Render Pipeline/Particles/Unlit"
{
	Properties
	{
		_BaseMap ("Base Map", 2D) = "white" {}
		_BaseColor ("Base Color", Color) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		[HDR] _EmissionColor ("Color", Color) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_Color ("color", Color) = (1,1,1,1)
		_MainTex ("Particle Texture", 2D) = "white" {}
	}

	SubShader
	{
		Tags
		{
			"Queue"="Transparent"
			"IgnoreProjector"="True"
			"RenderType"="Transparent"
			"PreviewType"="Plane"
		}
		Cull Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct appdata_t
			{
				float4 vertex : POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			sampler2D _BaseMap;
			sampler2D _MainTex;
			float4 _BaseMap_ST;
			float4 _MainTex_ST;
			fixed4 _BaseColor;
			fixed4 _Color;
			fixed4 _EmissionColor;

			v2f vert(appdata_t v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.color = v.color * _BaseColor * _Color;
				o.texcoord = TRANSFORM_TEX(v.texcoord, _BaseMap);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				fixed4 tex = tex2D(_BaseMap, i.texcoord);
				if (tex.a < 0.001)
				{
					tex = tex2D(_MainTex, i.texcoord);
				}
				fixed4 col = tex * i.color;
				col.rgb += _EmissionColor.rgb * col.a;
				return col;
			}
			ENDCG
		}
	}
}
