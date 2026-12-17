namespace BlackDeck.TMProAddressable;

[Nullable(0)]
[NullableContext(1)]
internal class TMProAddressable : MonoBehaviour, ITMProAddressable, IModule
{
	[CompilerGenerated]
	private struct <InitRemoteFont>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TMProAddressable <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public AssetReferenceT<TMP_FontAsset> font; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <InitRemoteFontSprite>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TMProAddressable <>4__this; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public AssetReferenceT<TMP_SpriteAsset> fontSprite; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private TMP_Settings settings; //Field offset: 0x20
	private TMP_SpriteAsset _defaultSpriteAsset; //Field offset: 0x28
	private TMP_FontAsset _defaultFontAsset; //Field offset: 0x30
	private List<TMP_SpriteCharacter> _mockCharacters; //Field offset: 0x38
	private bool _isRemoteFontSprite; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<TMP_SpriteAsset> _spriteAssetHandle; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<TMP_FontAsset> _fontAssetHandle; //Field offset: 0x60

	private TMP_FontAsset DefaultFontAsset
	{
		private get { } //Length: 132
	}

	private TMP_SpriteAsset DefaultSpriteAsset
	{
		private get { } //Length: 132
	}

	public override int Order
	{
		 get { } //Length: 8
	}

	public TMProAddressable() { }

	[CompilerGenerated]
	private bool <InitRemoteFontSprite>b__16_0(TMP_SpriteAsset x) { }

	private void Awake() { }

	private void ClearSpriteCharacterTable() { }

	private TMP_FontAsset get_DefaultFontAsset() { }

	private TMP_SpriteAsset get_DefaultSpriteAsset() { }

	public override int get_Order() { }

	private TMP_FontAsset GetDefaultFontAsset() { }

	private TMP_SpriteAsset GetDefaultSpriteAsset() { }

	private TMP_Settings GetSettings() { }

	public override bool HasCharacters(string text) { }

	public override void InitLocalMock(bool force = false) { }

	[AsyncStateMachine(typeof(<InitRemoteFont>d__17))]
	public override UniTask InitRemoteFont(AssetReferenceT<TMP_FontAsset> font, CancellationToken token) { }

	[AsyncStateMachine(typeof(<InitRemoteFontSprite>d__16))]
	public override UniTask InitRemoteFontSprite(AssetReferenceT<TMP_SpriteAsset> fontSprite, CancellationToken token) { }

	private void OnDestroy() { }

	public override void RemoveLocalMock() { }

}

