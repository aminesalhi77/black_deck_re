namespace Cysharp.Net.Http;

public sealed class ServerCertificateVerificationHandler : MulticastDelegate
{

	public ServerCertificateVerificationHandler(object object, IntPtr method) { }

	public override bool Invoke(string serverName, ReadOnlySpan<Byte> certificate, DateTimeOffset now) { }

}

