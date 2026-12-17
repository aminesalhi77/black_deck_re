using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarBastionBasePlayerInfo : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSelectDeck_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionBasePlayerInfo _003C_003E4__this;

		public bool isRemove;

		public ConfigEnums.GuildWarPosition warPosition;

		public int deckIndex;

		public int slot;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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

	[CompilerGenerated]
	private static Action<bool> m_OnSetShowPreloader;

	[SerializeField]
	[Space]
	protected GuildWarBastionUserState bastionUserState;

	[SerializeField]
	[Space]
	protected GameObject userState;

	[SerializeField]
	protected GameObject emptyState;

	protected IFeatureGuildWar FeatureGuildWar;

	protected IFeatureGuilds FeatureGuilds;

	protected IFeatureDecks FeatureDecks;

	protected IFeatureGodsDecks FeatureGodsDecks;

	protected IFeatureCardCollection FeatureCardCollection;

	protected readonly string BastionPopUpsLocKey;

	protected readonly string BastionInfoLocKey;

	protected readonly string GreenColorHex;

	protected string LossColorHex;

	protected string WinColorHex;

	protected Action ButtonAction;

	protected NetworkGuildWarChampion Champion;

	protected int DeckIndex;

	protected IConfigGuildWarMapLocation LocationConfig;

	protected bool IsGodSlot;

	public static event Action<bool> OnSetShowPreloader
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Prepare(IConfigGuildWarMapLocation locationConfig)
	{
	}

	[AsyncStateMachine(typeof(_003CSelectDeck_003Ed__24))]
	protected UniTask SelectDeck(ConfigEnums.GuildWarPosition warPosition, int slot, int deckIndex, bool isRemove, CancellationToken token)
	{
		return default;
	}
}
