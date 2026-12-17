namespace System.Runtime.CompilerServices;

[IsReadOnly]
internal struct ConfiguredAsyncDisposable
{
	private readonly IAsyncDisposable _source; //Field offset: 0x0
	private readonly bool _continueOnCapturedContext; //Field offset: 0x8

	internal ConfiguredAsyncDisposable(IAsyncDisposable source, bool continueOnCapturedContext) { }

	public ConfiguredValueTaskAwaitable DisposeAsync() { }

}

