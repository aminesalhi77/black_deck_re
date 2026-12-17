using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SayKitInternal;

public class FpsCounter
{
	[CompilerGenerated]
	private sealed class _003CReportFpsRoutine_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CReportFpsRoutine_003Ed__8(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static int FreeMemory;

	private static int lastFrames;

	private static float lastTime;

	private static int memoryCounter;

	private static bool _appWasPaused;

	private static int _appFrameRate;

	public static void Update()
	{
	}

	public static void ReportFps()
	{
	}

	[IteratorStateMachine(typeof(_003CReportFpsRoutine_003Ed__8))]
	public static IEnumerator ReportFpsRoutine()
	{
		return null;
	}

	public static void OnApplicationPause(bool pauseStatus)
	{
	}
}
