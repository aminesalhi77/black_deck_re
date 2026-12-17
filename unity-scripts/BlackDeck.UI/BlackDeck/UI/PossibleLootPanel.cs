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

public class PossibleLootPanel : PoolElement
{
	private class SetInfo
	{
		public int MinRank;

		public int MaxRank;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public PossibleLootPanel _003C_003E4__this;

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
	private TMP_Text description;

	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private Transform lootParent;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private ParticleSystem particleSystem;

	private IAssets _assets;

	private CancellationToken _token;

	private readonly List<IPoolElement> _lootItems;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(IReadOnlyList<IDataModelItem> loot, string icon, string descriptionText, ParticleSystem.MinMaxGradient color)
	{
	}

	private void SetupLoot(IReadOnlyList<IDataModelItem> loot)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__13))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void ResetParticleSystem()
	{
	}
}
