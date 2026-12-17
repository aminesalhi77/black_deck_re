using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck.Analytics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CalendarOfferPopUp : BaseWindowWithData<OfferPopUpWindowData>, IAnalyticsWindow
{
	[CompilerGenerated]
	private sealed class _003CSetupCoroutine_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CalendarOfferPopUp _003C_003E4__this;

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
		public _003CSetupCoroutine_003Ed__18(int _003C_003E1__state)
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

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private ScrollRect scroll;

	[SerializeField]
	private Transform daysRoot;

	[SerializeField]
	private GameObject timerState;

	[SerializeField]
	private TimerBarUI timerBar;

	private IFeatureOffers _featureOffers;

	private IFeatureTimer _featureTimer;

	private IDataOfferActive _progress;

	private DataTypes.SourceType _source;

	private IOfferConfig _config;

	private int _activeIndex;

	private readonly List<CalendarDayPanel> _dayPanels;

	private CalendarDayPanel _activeDayPanel;

	private bool _isTimerState;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	IReadOnlyDictionary<string, object> IAnalyticsWindow.ScreenShowAnalytics => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	[IteratorStateMachine(typeof(_003CSetupCoroutine_003Ed__18))]
	private IEnumerator SetupCoroutine()
	{
		return null;
	}

	public override void OnBack()
	{
	}

	public void OnCloseTap()
	{
	}

	private void ShowReward(string offerId, IReadOnlyList<IDataModelItem> rewards)
	{
	}

	private void TimerUpdatedHandler()
	{
	}
}
