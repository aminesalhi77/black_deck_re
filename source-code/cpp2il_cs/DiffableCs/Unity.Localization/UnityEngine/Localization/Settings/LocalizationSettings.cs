namespace UnityEngine.Localization.Settings;

[Nullable(0)]
[NullableContext(1)]
public class LocalizationSettings : ScriptableObject, IReset, IDisposable
{
	[CompilerGenerated]
	private sealed class <InitializeAndCallSelectedLocaleChangedCoroutine>d__82 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public LocalizationSettings <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Locale locale; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <InitializeAndCallSelectedLocaleChangedCoroutine>d__82(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal const string ConfigName = "com.unity.localization.settings"; //Field offset: 0x0
	internal const string PreloadLabel = "Preload"; //Field offset: 0x0
	internal const string LocaleLabel = "Locale"; //Field offset: 0x0
	internal static LocalizationSettings s_Instance; //Field offset: 0x0
	internal const string ConfigEditorLocale = "com.unity.localization-edit-locale"; //Field offset: 0x0
	internal const string IgnoreSettings = "IgnoreSettings"; //Field offset: 0x0
	[SerializeReference]
	private List<IStartupLocaleSelector> m_StartupSelectors; //Field offset: 0x18
	[SerializeReference]
	private ILocalesProvider m_AvailableLocales; //Field offset: 0x20
	[SerializeReference]
	private LocalizedAssetDatabase m_AssetDatabase; //Field offset: 0x28
	[SerializeReference]
	private LocalizedStringDatabase m_StringDatabase; //Field offset: 0x30
	[MetadataType(MetadataType::LocalizationSettings (256))]
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x38
	[SerializeField]
	internal LocaleIdentifier m_ProjectLocaleIdentifier; //Field offset: 0x40
	[SerializeField]
	private PreloadBehavior m_PreloadBehavior; //Field offset: 0x50
	[SerializeField]
	private bool m_InitializeSynchronously; //Field offset: 0x54
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	internal AsyncOperationHandle<LocalizationSettings> m_InitializingOperationHandle; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private AsyncOperationHandle<Locale> m_SelectedLocaleAsync; //Field offset: 0x70
	private Locale m_ProjectLocale; //Field offset: 0x88
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	private CallbackArray<Action`1<Locale>> m_SelectedLocaleChanged; //Field offset: 0x90
	[CompilerGenerated]
	private bool <IsChangingSelectedLocale>k__BackingField; //Field offset: 0xB8

	public event Action<Locale> OnSelectedLocaleChanged
	{
		 add { } //Length: 92
		 remove { } //Length: 88
	}

	public static event Action<Locale> SelectedLocaleChanged
	{
		 add { } //Length: 32
		 remove { } //Length: 32
	}

	public static LocalizedAssetDatabase AssetDatabase
	{
		 get { } //Length: 32
		 set { } //Length: 36
	}

	public static ILocalesProvider AvailableLocales
	{
		 get { } //Length: 32
		 set { } //Length: 36
	}

	internal bool HasSelectedLocaleChangedSubscribers
	{
		internal get { } //Length: 68
	}

	public static bool HasSettings
	{
		 get { } //Length: 128
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static AsyncOperationHandle<LocalizationSettings> InitializationOperation
	{
		 get { } //Length: 68
	}

	public static bool InitializeSynchronously
	{
		 get { } //Length: 28
		 set { } //Length: 36
	}

	public static LocalizationSettings Instance
	{
		 get { } //Length: 120
		 set { } //Length: 88
	}

	internal bool IsChangingSelectedLocale
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal bool IsPlaying
	{
		internal get { } //Length: 80
	}

	internal bool IsPlayingOrWillChangePlaymode
	{
		internal get { } //Length: 8
	}

	public static MetadataCollection Metadata
	{
		 get { } //Length: 28
	}

	internal override RuntimePlatform Platform
	{
		internal get { } //Length: 80
	}

	public static PreloadBehavior PreloadBehavior
	{
		 get { } //Length: 28
		 set { } //Length: 32
	}

	public static Locale ProjectLocale
	{
		 get { } //Length: 380
		 set { } //Length: 164
	}

	public static Locale SelectedLocale
	{
		 get { } //Length: 36
		 set { } //Length: 32
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public static AsyncOperationHandle<Locale> SelectedLocaleAsync
	{
		 get { } //Length: 72
	}

	public static List<IStartupLocaleSelector> StartupLocaleSelectors
	{
		 get { } //Length: 28
	}

	public static LocalizedStringDatabase StringDatabase
	{
		 get { } //Length: 32
		 set { } //Length: 36
	}

	public LocalizationSettings() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private AsyncOperationHandle<Locale> <GetSelectedLocaleAsync>b__87_0(AsyncOperationHandle op) { }

	public void add_OnSelectedLocaleChanged(Action<Locale> value) { }

	public static void add_SelectedLocaleChanged(Action<Locale> value) { }

	public static LocalizedAssetDatabase get_AssetDatabase() { }

	public static ILocalesProvider get_AvailableLocales() { }

	internal bool get_HasSelectedLocaleChangedSubscribers() { }

	public static bool get_HasSettings() { }

	public static AsyncOperationHandle<LocalizationSettings> get_InitializationOperation() { }

	public static bool get_InitializeSynchronously() { }

	public static LocalizationSettings get_Instance() { }

	[CompilerGenerated]
	internal bool get_IsChangingSelectedLocale() { }

	internal bool get_IsPlaying() { }

	internal bool get_IsPlayingOrWillChangePlaymode() { }

	public static MetadataCollection get_Metadata() { }

	internal override RuntimePlatform get_Platform() { }

	public static PreloadBehavior get_PreloadBehavior() { }

	public static Locale get_ProjectLocale() { }

	public static Locale get_SelectedLocale() { }

	public static AsyncOperationHandle<Locale> get_SelectedLocaleAsync() { }

	public static List<IStartupLocaleSelector> get_StartupLocaleSelectors() { }

	public static LocalizedStringDatabase get_StringDatabase() { }

	public override LocalizedAssetDatabase GetAssetDatabase() { }

	public override ILocalesProvider GetAvailableLocales() { }

	public override AsyncOperationHandle<LocalizationSettings> GetInitializationOperation() { }

	public static LocalizationSettings GetInstanceDontCreateDefault() { }

	public MetadataCollection GetMetadata() { }

	private static LocalizationSettings GetOrCreateSettings() { }

	public override Locale GetSelectedLocale() { }

	public override AsyncOperationHandle<Locale> GetSelectedLocaleAsync() { }

	public List<IStartupLocaleSelector> GetStartupLocaleSelectors() { }

	public override LocalizedStringDatabase GetStringDatabase() { }

	[IteratorStateMachine(typeof(<InitializeAndCallSelectedLocaleChangedCoroutine>d__82))]
	private IEnumerator InitializeAndCallSelectedLocaleChangedCoroutine(Locale locale) { }

	private void InvokeSelectedLocaleChanged(Locale locale) { }

	internal override void OnEnable() { }

	public override void OnLocaleRemoved(Locale locale) { }

	public void remove_OnSelectedLocaleChanged(Action<Locale> value) { }

	public static void remove_SelectedLocaleChanged(Action<Locale> value) { }

	public override void ResetState() { }

	private Locale SelectActiveLocale() { }

	protected private override Locale SelectLocaleUsingStartupSelectors() { }

	internal void SendLocaleChangedEvents(Locale locale) { }

	public static void set_AssetDatabase(LocalizedAssetDatabase value) { }

	public static void set_AvailableLocales(ILocalesProvider value) { }

	public static void set_InitializeSynchronously(bool value) { }

	public static void set_Instance(LocalizationSettings value) { }

	[CompilerGenerated]
	private void set_IsChangingSelectedLocale(bool value) { }

	public static void set_PreloadBehavior(PreloadBehavior value) { }

	public static void set_ProjectLocale(Locale value) { }

	public static void set_SelectedLocale(Locale value) { }

	public static void set_StringDatabase(LocalizedStringDatabase value) { }

	public void SetAssetDatabase(LocalizedAssetDatabase database) { }

	public void SetAvailableLocales(ILocalesProvider available) { }

	public void SetSelectedLocale(Locale locale) { }

	public void SetStringDatabase(LocalizedStringDatabase database) { }

	private override void System.IDisposable.Dispose() { }

	internal static void ValidateSettingsExist(string error = "") { }

}

