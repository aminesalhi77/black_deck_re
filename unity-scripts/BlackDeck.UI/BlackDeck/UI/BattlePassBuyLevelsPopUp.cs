using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BattlePassBuyLevelsPopUp : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendRequest_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DataBattlePassExpPurchaseRequest request;

		private UniTask<DataBattlePassExpPurchaseRequest>.Awaiter _003C_003Eu__1;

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
	private TMP_Text priceLevelText;

	[SerializeField]
	private TMP_Text price5LevelsText;

	[SerializeField]
	private TMP_Text price10LevelsText;

	private UniTask _buyLevelsTask;

	private IConfigLiveOpsEvent _config;

	private const string priceFormat = "<sprite name=Gem> {0}";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void BuyLevel()
	{
	}

	public void Buy5Levels()
	{
	}

	public void Buy10Levels()
	{
	}

	private void BuyLevels(int price, int levelsCount)
	{
	}

	[AsyncStateMachine(typeof(_003CSendRequest_003Ed__13))]
	private UniTask SendRequest(DataBattlePassExpPurchaseRequest request)
	{
		return default;
	}
}
