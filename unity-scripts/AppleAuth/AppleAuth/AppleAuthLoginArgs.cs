using AppleAuth.Enums;

namespace AppleAuth;

public struct AppleAuthLoginArgs(LoginOptions options, string nonce = null, string state = null)
{
	public readonly LoginOptions Options = LoginOptions.None;

	public readonly string Nonce = null;

	public readonly string State = null;
}
