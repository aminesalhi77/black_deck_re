using System;
using System.Runtime.CompilerServices;
using Sentry.Unity.Integrations;
using UnityEngine;

namespace Sentry.Unity;

[AddComponentMenu(null)]
public class SentryMonoBehaviour : MonoBehaviour
{
	private static SentryMonoBehaviour? _instance;

	[CompilerGenerated]
	private Action? m_ApplicationResuming;

	[CompilerGenerated]
	private Action? m_ApplicationPausing;

	internal bool _isRunning;

	private IApplication? _application;

	public static SentryMonoBehaviour Instance => null;

	internal IApplication Application
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event Action? ApplicationResuming
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action? ApplicationPausing
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void StartAwakeSpan(MonoBehaviour monoBehaviour)
	{
	}

	public void FinishAwakeSpan()
	{
	}

	public void UpdatePauseStatus(bool paused)
	{
	}

	internal void OnApplicationPause(bool pauseStatus)
	{
	}

	internal void OnApplicationFocus(bool hasFocus)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void Awake()
	{
	}
}
