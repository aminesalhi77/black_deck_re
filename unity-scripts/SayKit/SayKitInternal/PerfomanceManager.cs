using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SayKitInternal;

public class PerfomanceManager
{
	[CompilerGenerated]
	private sealed class _003CStartFPSRoutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int enabled;

		public int minFPSRate;

		public int minSpikes;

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
		public _003CStartFPSRoutine_003Ed__14(int _003C_003E1__state)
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

	private static int _enabled;

	public static float MinFPSRate;

	public static int MinSpikes;

	private static float _deltaTime;

	private static int _screenSpikes;

	private static int _screenTimestamp;

	private static string _screenName;

	private static int _appFrameRate;

	private static List<TagItem> _tagList;

	public static List<string> LastTrackedTags;

	private static string _lastTrackedFPS;

	public static string GameContext;

	private static void UpdateParameters(int minFPSRate, int minSpikes)
	{
	}

	public static void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CStartFPSRoutine_003Ed__14))]
	public static IEnumerator StartFPSRoutine(int enabled, int minFPSRate, int minSpikes)
	{
		return null;
	}

	public static string GetLastFPS()
	{
		return null;
	}

	private static void SaveFPS(int fps)
	{
	}

	public static void UpdateScreen(string screenName)
	{
	}

	public static void StartTag(string tagName, string extra)
	{
	}

	public static void EndTag(string tagName)
	{
	}

	private static void SaveNewTag(string tagName, TagItem tag, int duration)
	{
	}

	public static void StartTimeTag(string tagName, int seconds, string extra)
	{
	}

	private static void CheckTimeTags()
	{
	}

	private static void UpdateSpikes()
	{
	}
}
