using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.UI;

public sealed class CardSkinAssignPopUp : BaseWindowWithData<CardSkinAssignPopUpData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAssignCardSkinAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardSkinAssignPopUp _003C_003E4__this;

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

	private ISound _sound;

	private IFeatureCardSkins _featureCardSkins;

	private UniTask _assignTask;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public void OnAssignTap()
	{
	}

	[AsyncStateMachine(typeof(_003CAssignCardSkinAsync_003Ed__7))]
	private UniTask AssignCardSkinAsync(CancellationToken token)
	{
		return default;
	}

	private void PlaySfx()
	{
	}
}
