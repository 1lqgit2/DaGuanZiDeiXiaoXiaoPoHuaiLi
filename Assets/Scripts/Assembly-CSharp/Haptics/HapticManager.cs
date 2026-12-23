using System.Collections.Generic;
using System.ComponentModel;
using Gameplay.Objects;
using SRDebugger;
using UnityEngine;

namespace Haptics
{
	public static class HapticManager
	{
		[Range(0f, 1f)]
		[Category("Haptics")]
		[SROption]
		public static float CustomAmplitude;

		[Range(0f, 1f)]
		[Category("Haptics")]
		[SROption]
		public static float CustomFrequency;

		[Range(0f, 1f)]
		[SROption]
		[Category("Haptics")]
		public static float ObjectMinAmplitude;

		[SROption]
		[Range(0f, 1f)]
		[Category("Haptics")]
		public static float ObjectMaxAmplitude;

		[SROption]
		[Range(0f, 1f)]
		[Category("Haptics")]
		public static float ObjectMinFrequency;

		[Category("Haptics")]
		[Range(0f, 1f)]
		[SROption]
		public static float ObjectMaxFrequency;

		[SROption]
		public static float ThrottleWindowLength;

		[SROption]
		public static int ThrottleCount;

		private const int EmphasisThrottleKey = 0;

		private const int ObjectBreakThrottleKey = 0;

		private static readonly Dictionary<HapticType, (float windowStart, int count)> _presetThrottleDict;

		private static readonly Dictionary<int, (float windowStart, int count)> _emphasisThrottleDict;

		private static readonly Dictionary<int, (float windowStart, int count)> _objectBreakThrottleDict;

		private static bool _enabled;

		public static void Init()
		{
		}

		public static void Enable()
		{
		}

		public static void Disable()
		{
		}

		public static void Play(HapticType type)
		{
		}

		public static void PlayEmphasis(float amp, float freq)
		{
		}

		public static void PlayCustom()
		{
		}

		public static void PlayObjectBreak(ObjectType type, float volume)
		{
		}

		private static bool ShouldThrottle<T>(Dictionary<T, (float windowStart, int count)> dict, T key)
		{
			return false;
		}
	}
}
