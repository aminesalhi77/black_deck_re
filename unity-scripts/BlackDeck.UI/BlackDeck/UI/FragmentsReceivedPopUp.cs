using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class FragmentsReceivedPopUp : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollDelay_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FragmentsReceivedPopUp _003C_003E4__this;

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
	private TMP_Text fragmentsReceivedText;

	[Space]
	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private Image cardBorderImage;

	[Space]
	[SerializeField]
	private TMP_Text fragmentCountText;

	[SerializeField]
	[Space]
	private RectTransform scrollContentRect;

	[SerializeField]
	private RectTransform scrollRect;

	[SerializeField]
	private EffectScroll scroll;

	private readonly List<DonationInfoItem> _donationInfoItems;

	private IConfig _config;

	private ILocalization _localization;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private readonly string _cardSpriteFormat;

	private readonly string _localizeKey;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	protected override void ResetWindow()
	{
	}

	[AsyncStateMachine(typeof(_003CScrollDelay_003Ed__19))]
	private UniTask ScrollDelay(CancellationToken token)
	{
		return default;
	}
}
