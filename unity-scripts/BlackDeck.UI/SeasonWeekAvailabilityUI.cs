using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck;
using TMPro;
using UnityEngine;

public class SeasonWeekAvailabilityUI : MonoBehaviour, ILocalizable
{
	[CompilerGenerated]
	private sealed class _003CSetAnimatorParameters_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SeasonWeekAvailabilityUI _003C_003E4__this;

		public bool isAvailable;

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
		public _003CSetAnimatorParameters_003Ed__18(int _003C_003E1__state)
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
	[Header("SeasonWeekAvailabilityUI")]
	private string localizationKey;

	[SerializeField]
	private GameObject container;

	[SerializeField]
	private GameObject availableState;

	[SerializeField]
	private TMP_Text availableLabel;

	[SerializeField]
	private GameObject unavailableState;

	[SerializeField]
	private TMP_Text unavailableLabel;

	[SerializeField]
	private Animator animator;

	private ILocalization _localization;

	private bool _cachedAnimatorAvailableState;

	private string AvailableKey => null;

	private string UnavailableKey => null;

	public void Initialize(ILocalization localization)
	{
	}

	public void Setup(bool isAvailable, int? weekNumber)
	{
	}

	public void SetActive(bool isActive, bool isAvailable)
	{
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	[IteratorStateMachine(typeof(_003CSetAnimatorParameters_003Ed__18))]
	private IEnumerator SetAnimatorParameters(bool isAvailable)
	{
		return null;
	}

	private void SetupTexts(int weekNumber)
	{
	}

	public LocalizationValidationResult ValidateLocalizations(ILocalization localization)
	{
		return null;
	}

	private (string, SeasonWeekAvailabilityUI)[] FindAllPrefabsWithThisComponentInChildren()
	{
		return null;
	}
}
