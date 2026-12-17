using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.UI;

public class GuildWarBastionNextDefensePopUp : GuildWarBastionBasePopUp
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetBastionInfoAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionNextDefensePopUp _003C_003E4__this;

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

	private CancellationTokenSource? _tokenSource;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnGuildWarsChanged()
	{
	}

	[AsyncStateMachine(typeof(_003CGetBastionInfoAsync_003Ed__4))]
	private UniTask GetBastionInfoAsync(CancellationToken token)
	{
		return default;
	}

	protected override void RefreshBastion()
	{
	}

	private void OnSetShowPreloader(bool isShowPreloader)
	{
	}
}
