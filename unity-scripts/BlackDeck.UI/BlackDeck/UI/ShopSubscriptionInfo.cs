using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ShopSubscriptionInfo : BaseElement
{
	[CompilerGenerated]
	private sealed class _003CGetBonusLabels_003Ed__15 : IEnumerable<SubscriptionBonusLabel.Data>, IEnumerable, IEnumerator<SubscriptionBonusLabel.Data>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private SubscriptionBonusLabel.Data _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IConfigSubscription configSubscription;

		public IConfigSubscription _003C_003E3__configSubscription;

		public ShopSubscriptionInfo _003C_003E4__this;

		SubscriptionBonusLabel.Data IEnumerator<SubscriptionBonusLabel.Data>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CGetBonusLabels_003Ed__15(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<SubscriptionBonusLabel.Data> IEnumerable<SubscriptionBonusLabel.Data>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetBonusLabels_003Ed__16 : IEnumerable<SubscriptionBonusLabel.Data>, IEnumerable, IEnumerator<SubscriptionBonusLabel.Data>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private SubscriptionBonusLabel.Data _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ShopSubscriptionInfo _003C_003E4__this;

		private IConfigSubscription current;

		public IConfigSubscription _003C_003E3__current;

		private IConfigSubscription other;

		public IConfigSubscription _003C_003E3__other;

		SubscriptionBonusLabel.Data IEnumerator<SubscriptionBonusLabel.Data>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CGetBonusLabels_003Ed__16(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<SubscriptionBonusLabel.Data> IEnumerable<SubscriptionBonusLabel.Data>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[SerializeField]
	private TMP_Text nameLabel;

	[SerializeField]
	private GameObject activeLabel;

	[SerializeField]
	private GameObject instantBattlePanel;

	[SerializeField]
	private TMP_Text instantBattleLabel;

	[SerializeField]
	private SubscriptionBonusLabel[] bonusLabels;

	[SerializeField]
	private ShopSubscribePanel shopSubscribePanel;

	[SerializeField]
	private EffectGradientText goldenLabelEffect;

	[SerializeField]
	private RectTransform instantBattleInfoButton;

	private IConfigSubscription _configSubscription;

	private IFeatureSubscribe _featureSubscribe;

	public void Setup(IConfigSubscription configSubscription, IConfigSubscription otherConfigSubscription = null)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnSelect()
	{
	}

	public void ShowInstantBattleInfo()
	{
	}

	private void OnDestroy()
	{
	}

	[IteratorStateMachine(typeof(_003CGetBonusLabels_003Ed__15))]
	private IEnumerable<SubscriptionBonusLabel.Data> GetBonusLabels(IConfigSubscription configSubscription)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetBonusLabels_003Ed__16))]
	private IEnumerable<SubscriptionBonusLabel.Data> GetBonusLabels(IConfigSubscription current, IConfigSubscription other)
	{
		return null;
	}

	private bool TryGetBonusLabel(int current, int other, string labelId, string icon, out SubscriptionBonusLabel.Data labelData)
	{
		labelData = default;
		return false;
	}

	private int ToPercent(float value)
	{
		return 0;
	}

	private SubscriptionBonusLabel.Data GetShortBonusLabel(int value, string labelId, string icon)
	{
		return default;
	}

	private SubscriptionBonusLabel.Data CreateIconLabelData(string icon, string label)
	{
		return default;
	}

	private string Format(string localizationKey, int value, string valueColor = null)
	{
		return null;
	}

	private string Format(string localizationKey, string value, string valueColor = null)
	{
		return null;
	}

	private void SubscribeChanged()
	{
	}
}
