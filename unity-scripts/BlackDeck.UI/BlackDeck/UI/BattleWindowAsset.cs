using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class BattleWindowAsset : MonoBehaviour, IBattleWindowAsset
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleWindowAsset _003C_003E4__this;

		private UniTask<Sprite>.Awaiter _003C_003Eu__1;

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

	public Sprite FireTexture { get; private set; }

	public Sprite FrostTexture { get; private set; }

	public Sprite LightningTexture { get; private set; }

	public Sprite PoisonTexture { get; private set; }

	public Sprite GroundTexture { get; private set; }

	public Sprite ElementShieldTexture { get; private set; }

	[AsyncStateMachine(typeof(_003CLoad_003Ed__24))]
	public UniTask Load()
	{
		return default;
	}

	public void Unload()
	{
	}
}
