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

public abstract class MilestonePoint : GameItem
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimProcess_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MilestonePoint _003C_003E4__this;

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

	[SerializeField]
	protected GameObject normalState;

	[SerializeField]
	protected GameObject activeState;

	[SerializeField]
	protected GameObject notificationState;

	[SerializeField]
	[Space]
	protected GameObject checkIcon;

	[SerializeField]
	[Space]
	protected TMP_Text countText;

	protected IDataModelMission missionData;

	protected IReadOnlyList<IDataModelItem> rewards;

	protected bool isActiveState;

	protected UniTask claimReward;

	private IFeatureMissions _featureMissions;

	private IFeatureRewards _featureRewards;

	private string _spriteIcon;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelMission missionDataModel)
	{
	}

	public void Setup(IDataModelMission missionDataModel, string spriteIcon)
	{
	}

	protected virtual void SetCountValue(int value)
	{
	}

	protected override string GetCardSkinItemPoolTag()
	{
		return null;
	}

	private void SetActiveState(bool active)
	{
	}

	private void SetupMilestone(IDataModelMission missionDataModel)
	{
	}

	private void SetCheckState(bool checkOn)
	{
	}

	private void SetReward(IDataModelItem reward)
	{
	}

	protected virtual void RewardInfoButtonClick(ConfigEnums.CardInfoPage page = ConfigEnums.CardInfoPage.None)
	{
	}

	public virtual void OnButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003CClaimProcess_003Ed__23))]
	protected UniTask ClaimProcess(CancellationToken token)
	{
		return default;
	}

	protected virtual int GetCountValue()
	{
		return 0;
	}
}
