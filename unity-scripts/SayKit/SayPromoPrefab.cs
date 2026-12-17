using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Video;

public class SayPromoPrefab : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CshowBox_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SayPromoPrefab _003C_003E4__this;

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
		public _003CshowBox_003Ed__4(int _003C_003E1__state)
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

	public GameObject box;

	private VideoPlayer videoPlayer;

	private void Awake()
	{
	}

	private void init()
	{
	}

	[IteratorStateMachine(typeof(_003CshowBox_003Ed__4))]
	private IEnumerator showBox()
	{
		return null;
	}

	public void Show()
	{
	}

	public void Hide()
	{
	}

	private void Click()
	{
	}

	private void OnVideoPlayerError(VideoPlayer source, string message)
	{
	}
}
