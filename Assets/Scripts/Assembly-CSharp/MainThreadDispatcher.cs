using System;
using System.Collections.Generic;
using UnityEngine;

public class MainThreadDispatcher : MonoBehaviour
{
	private static readonly Queue<Action> _queue;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void Init()
	{
	}

	public static void Run(Action action)
	{
	}

	private void Update()
	{
	}
}
