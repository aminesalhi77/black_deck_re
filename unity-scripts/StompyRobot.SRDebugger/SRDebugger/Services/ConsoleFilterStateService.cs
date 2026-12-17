using System.Runtime.CompilerServices;
using UnityEngine;

namespace SRDebugger.Services;

public sealed class ConsoleFilterStateService
{
	[CompilerGenerated]
	private ConsoleStateChangedEventHandler m_FilterStateChange;

	private bool[] _states;

	public event ConsoleStateChangedEventHandler FilterStateChange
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

	public void SetState(LogType type, bool newState)
	{
	}

	public bool GetState(LogType type)
	{
		return false;
	}

	private static LogType GetType(LogType type)
	{
		return LogType.Error;
	}
}
