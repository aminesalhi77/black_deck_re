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

public class CardSkillUpgradeWindow : BaseCardUpgradeWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendStatistics_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardSkillUpgradeWindow _003C_003E4__this;

		public CancellationToken token;

		private Dictionary<string, int> _003CaddStatistics_003E5__2;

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
	protected TMP_Text titleText;

	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade;

	private IFeatureTutorial _featureTutorial;

	private IFeatureCardCollection _featureCardCollection;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnFindSkillTomeTap()
	{
	}

	private void OnCardAbilityUpgraded(IDataEventCardAbilityUpgraded eventData)
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	private void TriggerOpen()
	{
	}

	[AsyncStateMachine(typeof(_003CSendStatistics_003Ed__13))]
	private UniTask SendStatistics(CancellationToken token)
	{
		return default;
	}

	private void SetupTitle()
	{
	}
}
