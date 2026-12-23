Shader "UI/SimpleShine"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_ShineColor ("Shine Color", Color) = (1,1,1,1)
		_ShineIntensity ("Shine Intensity", Range(0, 2)) = 0.35
		_ShineWidth ("Shine Width", Range(0.001, 0.5)) = 0.12
		_ShineDuration ("Shine Duration", Float) = 0.8
		_WaitDuration ("Wait Duration", Float) = 2
		_ShineAngle ("Shine Angle Radians", Float) = 0.5
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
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

		Stencil
		{
			Ref [_Stencil]
			Comp [_StencilComp]
			Pass [_StencilOp]
			ReadMask [_StencilReadMask]
			WriteMask [_StencilWriteMask]
		}

		Cull Off
		Lighting Off
		ZWrite Off
		ZTest [unity_GUIZTestMode]
		Blend SrcAlpha OneMinusSrcAlpha
		ColorMask [_ColorMask]

		Pass
		{
			Name "Default"
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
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
				float4 worldPosition : TEXCOORD1;
			};

			sampler2D _MainTex;
			fixed4 _Color;
			fixed4 _TextureSampleAdd;
			float4 _ClipRect;
			float4 _MainTex_ST;
			fixed4 _ShineColor;
			float _ShineIntensity;
			float _ShineWidth;
			float _ShineDuration;
			float _WaitDuration;
			float _ShineAngle;

			v2f vert(appdata_t v)
			{
				v2f OUT;
				OUT.worldPosition = v.vertex;
				OUT.vertex = UnityObjectToClipPos(OUT.worldPosition);
				OUT.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
				OUT.color = v.color * _Color;
				return OUT;
			}

			fixed4 frag(v2f IN) : SV_Target
			{
				half4 color = (tex2D(_MainTex, IN.texcoord) + _TextureSampleAdd) * IN.color;

				// 简易扫光：不影响主贴图可见性
				float cycle = max(_ShineDuration + _WaitDuration, 0.001);
				float t = fmod(_Time.y, cycle);
				float shinePos = t / max(_ShineDuration, 0.001);
				float2 dir = float2(cos(_ShineAngle), sin(_ShineAngle));
				float d = dot(IN.texcoord - 0.5, dir) + 0.5;
				float band = 1.0 - saturate(abs(d - shinePos) / max(_ShineWidth, 0.001));
				band *= step(t, _ShineDuration);
				color.rgb += _ShineColor.rgb * band * _ShineIntensity * color.a;

				#ifdef UNITY_UI_CLIP_RECT
				color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);
				#endif

				#ifdef UNITY_UI_ALPHACLIP
				clip(color.a - 0.001);
				#endif

				return color;
			}
			ENDCG
		}
	}
}
