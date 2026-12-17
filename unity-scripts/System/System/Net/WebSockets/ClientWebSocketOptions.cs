using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace System.Net.WebSockets;

public sealed class ClientWebSocketOptions
{
	private bool _isReadOnly;

	private readonly List<string> _requestedSubProtocols;

	private readonly WebHeaderCollection _requestHeaders;

	private TimeSpan _keepAliveInterval;

	private IWebProxy _proxy;

	private X509CertificateCollection _clientCertificates;

	private CookieContainer _cookies;

	private int _receiveBufferSize;

	private int _sendBufferSize;

	private ArraySegment<byte>? _buffer;

	internal WebHeaderCollection RequestHeaders => null;

	internal List<string> RequestedSubProtocols => null;

	public IWebProxy Proxy
	{
		set
		{
		}
	}

	public X509CertificateCollection ClientCertificates => null;

	public CookieContainer Cookies => null;

	public TimeSpan KeepAliveInterval => default;

	internal int ReceiveBufferSize => 0;

	internal int SendBufferSize => 0;

	internal ArraySegment<byte>? Buffer => null;

	internal ClientWebSocketOptions()
	{
	}

	internal void SetToReadOnly()
	{
	}

	private void ThrowIfReadOnly()
	{
	}
}
