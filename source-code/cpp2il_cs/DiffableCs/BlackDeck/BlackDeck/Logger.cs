namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class Logger : ILogger
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public Logger <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public string message; //Field offset: 0x18
		[Nullable(0)]
		public string line; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		internal void <WriteInformation>b__0() { }

	}

	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Category>k__BackingField; //Field offset: 0x18

	[Nullable(2)]
	private IFeatureSentry _featureSentry
	{
		[NullableContext(2)]
		private get { } //Length: 284
	}

	private override DelegateString BlackDeck.ILogger.ZLogDebug
	{
		private get { } //Length: 120
	}

	private override DelegateString BlackDeck.ILogger.ZLogError
	{
		private get { } //Length: 120
	}

	private override DelegateString BlackDeck.ILogger.ZLogInformation
	{
		private get { } //Length: 120
	}

	private override DelegateString BlackDeck.ILogger.ZLogWarning
	{
		private get { } //Length: 120
	}

	[Nullable(2)]
	[PublicAPI]
	public string Category
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[PublicAPI]
	public string Type
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[NullableContext(2)]
	public Logger(string category, string type) { }

	private override DelegateString BlackDeck.ILogger.get_ZLogDebug() { }

	private override DelegateString BlackDeck.ILogger.get_ZLogError() { }

	private override DelegateString BlackDeck.ILogger.get_ZLogInformation() { }

	private override DelegateString BlackDeck.ILogger.get_ZLogWarning() { }

	[HideInCallstack]
	private string Format(string format) { }

	[NullableContext(2)]
	private IFeatureSentry get__featureSentry() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Category() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_Type() { }

	private void TrySendLog(string message, string line) { }

	[HideInCallstack]
	private void WriteDebug(string message) { }

	[HideInCallstack]
	private void WriteError(string message) { }

	[HideInCallstack]
	private void WriteInformation(string message) { }

	[HideInCallstack]
	private void WriteWarning(string message) { }

}

