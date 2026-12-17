using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardBigIconPopUp : BaseWindowWithData<CardBigIconPopUpData>, ISubWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimReward_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CardBigIconPopUp _003C_003E4__this;

		public CancellationToken token;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public CardBigIconPopUp _003C_003E4__this;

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
	private DownloadImage cardIcon;

	[SerializeField]
	private TMP_Text storyText;

	[SerializeField]
	private EffectScroll scrollRect;

	[SerializeField]
	private ImageTarget scrollImageTarget;

	[SerializeField]
	private GameObject rewardState;

	[SerializeField]
	private DailyRewardItem rewardItem;

	private IFeatureCodex _featureCodex;

	private IFeatureResources _featureResources;

	private IFeatureCardCollection _featureCardCollection;

	private IDeckCard _deckCard;

	private IReadOnlyList<IDataModelItem> _reward;

	private bool _isShowRewardState;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected virtual void SetImage(IDeckCard deckCard)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupCard()
	{
	}

	private void SetupSkin()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__20))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void SetupReward()
	{
	}

	private void OnResourcesChanged()
	{
	}

	private void ShowReward(IReadOnlyList<IDataModelItem> items)
	{
	}

	[AsyncStateMachine(typeof(_003CClaimReward_003Ed__24))]
	private UniTaskVoid ClaimReward(CancellationToken token)
	{
		return default;
	}

	private void OnCardDestroyed(string id)
	{
	}
}
