namespace UnityEngine.Localization;

[Nullable(0)]
[NullableContext(1)]
public class Locale : ScriptableObject, IEquatable<Locale>, IComparable<Locale>, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <GetFallbacks>d__20 : IEnumerable<Locale>, IEnumerable, IEnumerator<Locale>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Locale <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		[Nullable(0)]
		public Locale <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private HashSet<Locale> <processedLocales>5__2; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1})]
		private PooledObject<HashSet`1<Locale>> <>7__wrap2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IList<IMetadata> <entries>5__4; //Field offset: 0x48
		private int <i>5__5; //Field offset: 0x50

		private override Locale System.Collections.Generic.IEnumerator<UnityEngine.Localization.Locale>.Current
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
		public <GetFallbacks>d__20(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Locale> System.Collections.Generic.IEnumerable<UnityEngine.Localization.Locale>.GetEnumerator() { }

		[DebuggerHidden]
		private override Locale System.Collections.Generic.IEnumerator<UnityEngine.Localization.Locale>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeField]
	private LocaleIdentifier m_Identifier; //Field offset: 0x18
	[MetadataType(MetadataType::Locale (1))]
	[SerializeField]
	private MetadataCollection m_Metadata; //Field offset: 0x28
	[SerializeField]
	private string m_LocaleName; //Field offset: 0x30
	[SerializeField]
	private string m_CustomFormatCultureCode; //Field offset: 0x38
	[SerializeField]
	private bool m_UseCustomFormatter; //Field offset: 0x40
	[SerializeField]
	private ushort m_SortOrder; //Field offset: 0x42
	private IFormatProvider m_Formatter; //Field offset: 0x48

	public string CustomFormatterCode
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public override IFormatProvider Formatter
	{
		 get { } //Length: 72
		 set { } //Length: 8
	}

	public LocaleIdentifier Identifier
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	public string LocaleName
	{
		 get { } //Length: 124
		 set { } //Length: 8
	}

	public MetadataCollection Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ushort SortOrder
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool UseCustomFormatter
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public Locale() { }

	public override int CompareTo(Locale other) { }

	public static Locale CreateLocale(CultureInfo cultureInfo) { }

	public static Locale CreateLocale(SystemLanguage language) { }

	public static Locale CreateLocale(LocaleIdentifier identifier) { }

	public static Locale CreateLocale(string code) { }

	public override bool Equals(Locale other) { }

	public string get_CustomFormatterCode() { }

	public override IFormatProvider get_Formatter() { }

	public LocaleIdentifier get_Identifier() { }

	public string get_LocaleName() { }

	public MetadataCollection get_Metadata() { }

	public ushort get_SortOrder() { }

	public bool get_UseCustomFormatter() { }

	[Obsolete("GetFallback is obsolete, please use GetFallbacks.")]
	public override Locale GetFallback() { }

	[IteratorStateMachine(typeof(<GetFallbacks>d__20))]
	public IEnumerable<Locale> GetFallbacks() { }

	internal static CultureInfo GetFormatter(bool useCustom, LocaleIdentifier localeIdentifier, string customCode) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_CustomFormatterCode(string value) { }

	public override void set_Formatter(IFormatProvider value) { }

	public void set_Identifier(LocaleIdentifier value) { }

	public void set_LocaleName(string value) { }

	public void set_Metadata(MetadataCollection value) { }

	public void set_SortOrder(ushort value) { }

	public void set_UseCustomFormatter(bool value) { }

	public virtual string ToString() { }

}

