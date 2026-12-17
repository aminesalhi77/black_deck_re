using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsSummonButtonsPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSummonItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GodsSummonButtonsPanel _003C_003E4__this;

		public int amount;

		public ConfigEnums.ResourceType resource;

		public int price;

		public CancellationToken token;

		private UniTask<System.Collections.Generic.IReadOnlyList<ISummonItem>>.Awaiter _003C_003Eu__1;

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
	private SummonButton summonButton1;

	[SerializeField]
	private SummonButton summonButton10;

	[SerializeField]
	[Space]
	private GameObject discountRightButton;

	[SerializeField]
	private TMP_Text discountRightButtonText;

	private const int SUMMON_COUNT = 1;

	private const int SUMMON_COUNT_N = 10;

	private IFeatureGodsSummon _featureGodsSummon;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	private void SetupSummon1Button()
	{
	}

	private void SetupSummon10Button()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnSummon1ButtonTap()
	{
	}

	public void OnSummon10ButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003CSummonItem_003Ed__14))]
	private UniTask SummonItem(int amount, ConfigEnums.ResourceType resource, int price, CancellationToken token)
	{
		return default;
	}
}
