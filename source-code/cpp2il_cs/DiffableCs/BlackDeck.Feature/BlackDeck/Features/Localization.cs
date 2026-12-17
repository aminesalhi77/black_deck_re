namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class Localization : ILocalization
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__11_0() { }

	}

	[CompilerGenerated]
	private struct <LocalizationLoad>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Localization <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string bundleName; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private AsyncOperationHandle<StringTable> <asyncOperationHandle>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private TableReference _localizationTable; //Field offset: 0x10
	private LocalizationSheet _builtInLocalizationSheet; //Field offset: 0x30
	[CompilerGenerated]
	private Action LocalizationChanged; //Field offset: 0x38
	private readonly Dictionary<String, Dictionary`2<String, ILocalizationLanguageData>> _dictionary; //Field offset: 0x40
	[Nullable(2)]
	private readonly ILogger _logger; //Field offset: 0x48
	[Nullable(2)]
	private StringTable _stringTable; //Field offset: 0x50

	public override event Action LocalizationChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override string Language
	{
		 get { } //Length: 100
		 set { } //Length: 8
	}

	public Localization(TableReference localizationTable, LocalizationSheet builtInLocalizationSheet) { }

	[CompilerGenerated]
	public override void add_LocalizationChanged(Action value) { }

	private void AddLocalizationSheet(ILocalizationSheet localizationSheet) { }

	private void AutoLanguage() { }

	public override string get_Language() { }

	public override void InitBuiltInLocalization() { }

	public override bool IsHaveLocalize(string keys) { }

	[AsyncStateMachine(typeof(<LocalizationLoad>d__14))]
	public override UniTask LocalizationLoad(string bundleName, CancellationToken token) { }

	public void LocalizationRelease() { }

	public override string Localize(string localizationKey) { }

	public override string Localize(string localizationKey, Object[] args) { }

	private void OnDestroy() { }

	private void OverrideSystemLanguage(string language, bool notify) { }

	[CompilerGenerated]
	public override void remove_LocalizationChanged(Action value) { }

	public override void set_Language(string value) { }

	public override LocalizationValidationResult ValidateSimple(IEnumerable<String> keys) { }

}

