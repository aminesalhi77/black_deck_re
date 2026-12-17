using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace NativeShareNamespace;

public class NSCallbackHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003COnApplicationFocus_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool focus;

		public NSCallbackHelper _003C_003E4__this;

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
		public _003COnApplicationFocus_003Ed__6(int _003C_003E1__state)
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

	public NativeShare.ShareResultCallback callback;

	private NativeShare.ShareResult result;

	private string shareTarget;

	private bool resultReceived;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003COnApplicationFocus_003Ed__6))]
	private IEnumerator OnApplicationFocus(bool focus)
	{
		return null;
	}

	public void OnShareCompleted(int resultRaw, string shareTarget)
	{
	}
}
