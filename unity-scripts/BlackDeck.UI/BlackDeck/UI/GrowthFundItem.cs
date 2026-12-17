using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GrowthFundItem : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GrowthFundItem _003C_003E4__this;

		private UniTask<System.Collections.Generic.IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	protected GameItem lootItem;

	[SerializeField]
	protected TMP_Text label;

	[SerializeField]
	protected RectTransform unavailableState;

	[SerializeField]
	protected RectTransform availableState;

	[SerializeField]
	protected RectTransform claimedState;

	[SerializeField]
	protected GameObject yellowBorder;

	[SerializeField]
	private TMP_Text rankText;

	[SerializeField]
	private GameObject rankState;

	protected GrowthFundItemController _controller;

	protected UniTask _claimProcess;

	public virtual void Setup(GrowthFundItemController controller)
	{
	}

	public virtual void OnClaim()
	{
	}

	protected void Claim()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimAsync_003Ed__13))]
	private UniTask ClaimAsync()
	{
		return default;
	}
}
