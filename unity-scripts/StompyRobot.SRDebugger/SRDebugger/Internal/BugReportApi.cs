using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace SRDebugger.Internal;

internal class BugReportApi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSubmit_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BugReportApi _003C_003E4__this;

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
		public _003CSubmit_003Ed__9(int _003C_003E1__state)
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

	private string _apiKey;

	private BugReport _bugReport;

	private bool _isBusy;

	private UnityWebRequest _webRequest;

	private Action<BugReportSubmitResult> _onComplete;

	private IProgress<float> _progress;

	public static void Submit(BugReport report, string apiKey, Action<BugReportSubmitResult> onComplete, IProgress<float> progress)
	{
	}

	private void Init(BugReport report, string apiKey, Action<BugReportSubmitResult> onComplete, IProgress<float> progress)
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CSubmit_003Ed__9))]
	private IEnumerator Submit()
	{
		return null;
	}

	private void SetCompletionState(BugReportSubmitResult result)
	{
	}

	private static string BuildJsonRequest(BugReport report)
	{
		return null;
	}

	private static List<List<string>> CreateConsoleDump()
	{
		return null;
	}
}
