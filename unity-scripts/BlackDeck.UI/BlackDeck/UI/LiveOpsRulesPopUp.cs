using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsRulesPopUp : BaseWindowWithData<LiveOpsWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollDelay_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public LiveOpsRulesPopUp _003C_003E4__this;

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
	private EffectScroll scroll;

	[SerializeField]
	private RectTransform scrollRect;

	[SerializeField]
	private LiveOpsRulesPanel liveOpsRulesPanel;

	[SerializeField]
	[Space]
	private DownloadImage titleImage;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private TMP_Text infoText;

	[Space]
	[SerializeField]
	private RectTransform titlePanel;

	private IFeatureLiveOps _featureLiveOps;

	private string _id;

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

	[AsyncStateMachine(typeof(_003CScrollDelay_003Ed__15))]
	private UniTask ScrollDelay(CancellationToken token)
	{
		return default;
	}
}
