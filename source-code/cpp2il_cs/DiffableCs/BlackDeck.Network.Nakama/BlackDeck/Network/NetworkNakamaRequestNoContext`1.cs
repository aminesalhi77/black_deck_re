namespace BlackDeck.Network;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal abstract class NetworkNakamaRequestNoContext : NetworkRequestBase2<TResult>
{
	protected readonly ILogger logger; //Field offset: 0x0

	protected NetworkNakamaRequestNoContext`1() { }

	protected override void Retry(int retryNumber, Retry retryInfo) { }

}

