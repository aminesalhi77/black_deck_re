using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public class MainThreadDispatcher : MonoBehaviour
{
	private static readonly Queue<Action> _queue;

	private static readonly object _lock;

	public static int ThreadId { get; private set; }

	private void Awake()
	{
	}

	public static void Enqueue(Action action)
	{
	}

	private void Update()
	{
	}
}
