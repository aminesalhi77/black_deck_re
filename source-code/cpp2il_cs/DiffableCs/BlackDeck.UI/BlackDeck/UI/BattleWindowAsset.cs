namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowAsset : MonoBehaviour, IBattleWindowAsset
{
	[CompilerGenerated]
	private struct <Load>d__24 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleWindowAsset <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private Awaiter<Sprite> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private Sprite <FireTexture>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Sprite <FrostTexture>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Sprite <LightningTexture>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Sprite <PoisonTexture>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Sprite <GroundTexture>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Sprite <ElementShieldTexture>k__BackingField; //Field offset: 0x48

	public private override Sprite ElementShieldTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Sprite FireTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Sprite FrostTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Sprite GroundTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Sprite LightningTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private override Sprite PoisonTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleWindowAsset() { }

	[CompilerGenerated]
	public override Sprite get_ElementShieldTexture() { }

	[CompilerGenerated]
	public override Sprite get_FireTexture() { }

	[CompilerGenerated]
	public override Sprite get_FrostTexture() { }

	[CompilerGenerated]
	public override Sprite get_GroundTexture() { }

	[CompilerGenerated]
	public override Sprite get_LightningTexture() { }

	[CompilerGenerated]
	public override Sprite get_PoisonTexture() { }

	[AsyncStateMachine(typeof(<Load>d__24))]
	public UniTask Load() { }

	[CompilerGenerated]
	private void set_ElementShieldTexture(Sprite value) { }

	[CompilerGenerated]
	private void set_FireTexture(Sprite value) { }

	[CompilerGenerated]
	private void set_FrostTexture(Sprite value) { }

	[CompilerGenerated]
	private void set_GroundTexture(Sprite value) { }

	[CompilerGenerated]
	private void set_LightningTexture(Sprite value) { }

	[CompilerGenerated]
	private void set_PoisonTexture(Sprite value) { }

	public void Unload() { }

}

