using System.Collections.Generic;
using Service;
using UnityEngine;

namespace Audio
{
	public class AudioHelper : ServiceMonoBehaviour
	{
		private const int InitialPoolSize = 10;

		private readonly List<AudioSource> _pool;

		private AudioSource _musicSource;

		private bool _sfxEnabled;

		private bool _musicEnabled;

		private const float ThrottleWindowLength = 0.1f;

		private const int ThrottleCount = 3;

		private Dictionary<AudioType, (float windowStart, int count)> _sfxThrottleDict;

		private Dictionary<AudioType, List<AudioClip>> _map;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void CreateInstance()
		{
		}

		private void Start()
		{
		}

		private void CreateMusicSource()
		{
		}

		private void CacheMap()
		{
		}

		private AudioSource CreateSource()
		{
			return null;
		}

		public void PlayMusicForCurrentScene()
		{
		}

		private AudioSource GetFreeSource()
		{
			return null;
		}

		private AudioClip GetRandomClipForType(AudioType type)
		{
			return null;
		}

		public void PlaySfx(AudioType type)
		{
		}

		private void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
		{
		}

		private bool ShouldThrottle(AudioType type)
		{
			return false;
		}

		public void StopMusic()
		{
		}

		public void StopAll()
		{
		}

		public void EnableSfx()
		{
		}

		public void DisableSfx()
		{
		}
	}
}
