using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class ArenaPreBattleWindow : BaseWindow, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartBattle_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public ArenaPreBattleWindow _003C_003E4__this;

		public CancellationToken token;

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
	private TopPanel topPanel;

	[SerializeField]
	private ArenaEnemyPreBattleElement enemyPreBattleElement;

	[SerializeField]
	private DecksPreBattlePanel enemyDecks;

	[SerializeField]
	private DecksPreBattlePanel myDecks;

	[SerializeField]
	private TMP_Text battleText;

	[SerializeField]
	[Space]
	private TMP_Text nameEnemy;

	private IFeatureResources _featureResources;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTutorial _featureTutorial;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureDecks _featureDecks;

	private IFeatureArena _featureArena;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private const int CostValue = 1;

	private bool _started;

	private bool _waitAdInterstitial;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	private void UpdateButtons()
	{
	}

	public void Setup(IDataModelArenaPlayer enemyPlayer)
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnBattleTap()
	{
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__33))]
	private UniTaskVoid StartBattle(CancellationToken token)
	{
		return default;
	}

	private void OnAfterInterstitial()
	{
	}
}
