using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class InfoPopUp : BaseWindow, ISubWindow, IGuildWindow
{
	public delegate TimeSpan TimeSpanMessage();

	[CompilerGenerated]
	private sealed class _003CSetupCoroutine_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InfoPopUp _003C_003E4__this;

		private int _003Ci_003E5__2;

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
		public _003CSetupCoroutine_003Ed__28(int _003C_003E1__state)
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

	private TimeSpanMessage _timeSpanMessage;

	[Header("Unique")]
	[SerializeField]
	private CanvasGroup canvasGroup;

	[Space]
	[SerializeField]
	private ContentSizeFitter infoSizeFitter;

	[Space]
	[SerializeField]
	protected TextMeshProUGUI labelText;

	[SerializeField]
	protected TextMeshProUGUI infoText;

	[SerializeField]
	[Space]
	private GameObject backgroundObject;

	[SerializeField]
	private GameObject goButton;

	[SerializeField]
	[Space]
	private GameObject timerContainer;

	[SerializeField]
	private TimerBarUI timerBar;

	private IFeatureRank _featureRank;

	private bool _isSaveRect;

	private RectTransform _saveRect;

	private Vector2 _savePosition;

	protected string Label;

	protected string Info;

	private string _add;

	private TimeSpan _time;

	private string _button;

	private readonly Vector3[] _fourCornersArray;

	private bool _isGoButtonNotNull;

	private bool _isInfoTextNotNull;

	private const float Padding = 28f;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	[IteratorStateMachine(typeof(_003CSetupCoroutine_003Ed__28))]
	private IEnumerator SetupCoroutine()
	{
		return null;
	}

	public void SetTimer(string label, TimeSpan timeSpan)
	{
	}

	public void SetText(string label, string info)
	{
	}

	public virtual void SetTimer(string label, string info, string icon, Color timerColor, TimeSpanMessage timeSpanMessage)
	{
	}

	public void SetText(string label, string info, string add, TimeSpanMessage timeSpanMessage)
	{
	}

	protected virtual List<GameObject> GetTapGameObjects()
	{
		return null;
	}

	private void SetInfoText(string infoString)
	{
	}

	private void Update()
	{
	}

	private void UpdateSize()
	{
	}

	public void SetPosition(RectTransform rect)
	{
	}

	public void SetPosition(Vector2 position)
	{
	}

	private void ApplyPosition()
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	public void OnPressButton()
	{
	}
}
