namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public sealed class CardSkinAssignPopUp : BaseWindowWithData<CardSkinAssignPopUpData>
{
	[CompilerGenerated]
	private struct <AssignCardSkinAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardSkinAssignPopUp <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private ISound _sound; //Field offset: 0x120
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x128
	private UniTask _assignTask; //Field offset: 0x130

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CardSkinAssignPopUp() { }

	[AsyncStateMachine(typeof(<AssignCardSkinAsync>d__7))]
	private UniTask AssignCardSkinAsync(CancellationToken token) { }

	public virtual WindowType get_WindowType() { }

	public void OnAssignTap() { }

	public virtual void OnCreate() { }

	private void PlaySfx() { }

}

