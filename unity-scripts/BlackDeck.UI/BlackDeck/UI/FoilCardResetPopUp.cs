using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FoilCardResetPopUp : BaseWindowWithData<FoilWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CResetFoilAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FoilCardResetPopUp _003C_003E4__this;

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
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	private TMP_Text foilResetText;

	[SerializeField]
	private TMP_Text resourceTypeText;

	[SerializeField]
	private TMP_Text returnAmountText;

	private IFeatureFoil _featureFoil;

	private UniTask _purchaseTask;

	private const string FOIL_RESET_FORMAT = "{0} <sprite name=Arrow> 0";

	private const string RETURN_AMOUNT_FORMAT = "+{0}";

	private const string RESOURCE_TYPE_FORMAT = "Info.Inventory.Materials.{0}Label";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	public void ResetCardFoilTap()
	{
	}

	[AsyncStateMachine(typeof(_003CResetFoilAsync_003Ed__16))]
	private UniTask ResetFoilAsync(CancellationToken token)
	{
		return default;
	}
}
