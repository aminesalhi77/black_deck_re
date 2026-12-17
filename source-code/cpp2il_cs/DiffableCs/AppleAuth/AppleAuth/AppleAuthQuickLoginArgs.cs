namespace AppleAuth;

[Nullable(0)]
[NullableContext(1)]
public struct AppleAuthQuickLoginArgs
{
	public readonly string Nonce; //Field offset: 0x0
	public readonly string State; //Field offset: 0x8

	public AppleAuthQuickLoginArgs(string nonce = null, string state = null) { }

}

