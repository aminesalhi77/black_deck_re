using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class GuildWarBastionNextDefensePlayerInfo : GuildWarBastionBasePlayerInfo
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public GuildWarBastionNextDefensePlayerInfo _003C_003E4__this;

		public DeckBuilderWindow deckBuilderWindow;

		internal bool _003CApplyDeckAsync_003Eb__0()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CApplyDeckAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildWarBastionNextDefensePlayerInfo _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass19_0 _003C_003E8__1;

		private ConfigEnums.DeckType _003CdeckType_003E5__2;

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
	private GameObject highlightState;

	[SerializeField]
	[Space]
	private GameObject removeButtonState;

	[SerializeField]
	private GameObject applyButtonState;

	[SerializeField]
	private GameObject readyState;

	[SerializeField]
	[Space]
	private HorizontalLayoutGroup deckLayout;

	[SerializeField]
	private RectTransform deckContent;

	private readonly List<GuildWarBastionBaseCard> _deckCards;

	private ConfigEnums.GuildWarPosition _warPosition;

	private int _slot;

	private bool _isVisible;

	private readonly int _cardLayoutSpacing;

	private readonly int _godsLayoutSpacing;

	public void Setup(ConfigEnums.GuildWarPosition warPosition, int slot, NetworkGuildWarChampion playerChampion, IGuildWarBastionInfo bastionInfo)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnApplyDeckButtonTap()
	{
	}

	public void OnRemoveDeckButtonTap()
	{
	}

	public void OpenPlayerInfoOnClick()
	{
	}

	private void NotChampionButtonAction()
	{
	}

	private void OpenChampionInfoButtonAction()
	{
	}

	[AsyncStateMachine(typeof(_003CApplyDeckAsync_003Ed__19))]
	private UniTask ApplyDeckAsync(CancellationToken token)
	{
		return default;
	}

	private void AddCardToDeck(NetworkUserInfo userInfo, IDataModelCard cardModel, string poolTag)
	{
	}
}
