Shader "Unlit/CircularCutoutPanel"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_HolePositionX ("Hole Position X", Range(0, 1)) = 0.5
		_HolePositionY ("Hole Position Y", Range(0, 1)) = 0.5
		_HoleInnerWidth ("Hole Inner Width", Range(0, 1)) = 0.4
		_HoleOuterWidth ("Hole Outer Width", Range(0, 1)) = 0.5
		_PanelColor ("Panel Color", Color) = (0,0,0,0.8)
	}

	SubShader
	{
		Tags
		{
			"Queue"="Transparent"
			"IgnoreProjector"="True"
			"RenderType"="Transparent"
			"PreviewType"="Plane"
			"CanUseSpriteAtlas"="True"
		}

		Cull Off
		Lighting Off
		ZWrite Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "UnityUI.cginc"

			struct appdata_t
			{
				float4 vertex : POSITION;
				float4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			struct v2f
			{
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _HolePositionX;
			float _HolePositionY;
			float _HoleInnerWidth;
			float _HoleOuterWidth;
			fixed4 _PanelColor;

			v2f vert(appdata_t v)
			{
				v2f OUT;
				OUT.vertex = UnityObjectToClipPos(v.vertex);
				OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
				OUT.color = v.color;
				return OUT;
			}

			fixed4 frag(v2f IN) : SV_Target
			{
				fixed4 tex = tex2D(_MainTex, IN.texcoord);
				fixed4 color = tex * IN.color;
				if (tex.a < 0.01)
				{
					color = _PanelColor * IN.color;
				}

				float2 uv = IN.texcoord;
				float2 hole = float2(_HolePositionX, _HolePositionY);
				float dist = distance(uv, hole);
				float outer = max(_HoleOuterWidth, _HoleInnerWidth + 0.001);
				float mask = smoothstep(_HoleInnerWidth, outer, dist);
				color.a *= mask;
				return color;
			}
			ENDCG
		}
	}
}
