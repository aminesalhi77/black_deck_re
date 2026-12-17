using System.Runtime.CompilerServices;
using SRDebugger.Services;
using SRF.Service;
using UnityEngine;

namespace Assets.StompyRobot.SRDebugger.Scripts.Services.Implementation;

[Service(typeof(IConsoleFilterState))]
public sealed class ConsoleFilterStateService : IConsoleFilterState
{
	[CompilerGenerated]
	private ConsoleStateChangedEventHandler m_FilterStateChange;

	private readonly bool[] _states;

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

	public void SetConsoleFilterState(LogType type, bool newState)
	{
	}

	public bool GetConsoleFilterState(LogType type)
	{
		return false;
	}

	private static LogType GetType(LogType type)
	{
		return LogType.Error;
	}
}
