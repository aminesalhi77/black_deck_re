using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SoulMixerPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CMixSoulsAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SoulMixerPopUp _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[SerializeField]
	[Header("Unique")]
	private SoulStatic fromSoulStatic;

	[SerializeField]
	private SoulStatic toSoulStatic;

	[SerializeField]
	private Slider slider;

	[SerializeField]
	private TMP_Text sliderText;

	[SerializeField]
	private CoinButton mixButton;

	[SerializeField]
	private SwapStateButton minusButton;

	[SerializeField]
	private SwapStateButton plusButton;

	[SerializeField]
	private SwapStateButton maxButton;

	[SerializeField]
	private SoulButton[] soulButtons;

	private IFeatureCardAscension _featureCardAscension;

	private int _amount;

	private int _minValue;

	private int _maxValue;

	private int _currentValue;

	private int _gold;

	private IReadOnlyList<IResourceItem> _soulResources;

	private bool _selectedResourceTypeInit;

	private ConfigEnums.ResourceType _selectedResourceType;

	private UniTask _currentTask;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void Setup(ConfigEnums.ResourceType resourceType)
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	public void OnMinusTap()
	{
	}

	public void OnPlusTap()
	{
	}

	public void OnMaxTap()
	{
	}

	public void OnMixTap()
	{
	}

	[AsyncStateMachine(typeof(_003CMixSoulsAsync_003Ed__28))]
	private UniTask MixSoulsAsync()
	{
		return default;
	}

	public void OnUpdateSlider()
	{
	}

	private void UpdateSouls()
	{
	}

	private void OnResourceChanged(IEventBase eventBase)
	{
	}

	private void UpdatePrice()
	{
	}

	private void OnSelectedSoulButton(SoulButton selectedSoulButton)
	{
	}

	private void OnSelectedResourceType(ConfigEnums.ResourceType selectedResourceType)
	{
	}

	private void OnMixSouls(ConfigEnums.ResourceType arg1, int arg2)
	{
	}
}
