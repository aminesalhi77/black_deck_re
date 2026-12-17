namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LeavePopUp : BaseWindowWithData<UserInfoWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private struct <LeaveAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public LeavePopUp <>4__this; //Field offset: 0x10
		public CancellationToken token; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	protected TMP_Text descriptionText; //Field offset: 0x120
	private IFeatureGuilds _featureGuilds; //Field offset: 0x128

	public virtual bool IsDataCanBeNull
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LeavePopUp() { }

	public virtual bool get_IsDataCanBeNull() { }

	public virtual WindowType get_WindowType() { }

	[AsyncStateMachine(typeof(<LeaveAsync>d__9))]
	private UniTaskVoid LeaveAsync(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void OnLeaveTap() { }

	protected virtual void OnOpen() { }

}

