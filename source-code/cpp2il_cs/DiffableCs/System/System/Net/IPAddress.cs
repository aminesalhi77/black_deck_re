namespace System.Net;

public class IPAddress
{
	private sealed class ReadOnlyIPAddress : IPAddress
	{

		public ReadOnlyIPAddress(long newAddress) { }

	}

	public static readonly IPAddress Any; //Field offset: 0x0
	internal const long LoopbackMask = 255; //Field offset: 0x0
	internal const int NumberOfLabels = 8; //Field offset: 0x0
	public static readonly IPAddress Loopback; //Field offset: 0x8
	public static readonly IPAddress Broadcast; //Field offset: 0x10
	public static readonly IPAddress None; //Field offset: 0x18
	public static readonly IPAddress IPv6Any; //Field offset: 0x20
	public static readonly IPAddress IPv6Loopback; //Field offset: 0x28
	public static readonly IPAddress IPv6None; //Field offset: 0x30
	private uint _addressOrScopeId; //Field offset: 0x10
	private readonly UInt16[] _numbers; //Field offset: 0x18
	private string _toString; //Field offset: 0x20
	private int _hashCode; //Field offset: 0x28

	[Obsolete("This property has been deprecated. It is address family dependent. Please use IPAddress.Equals method to perform comparisons. https://go.microsoft.com/fwlink/?linkid=14202")]
	public long Address
	{
		 get { } //Length: 80
		 set { } //Length: 184
	}

	public AddressFamily AddressFamily
	{
		 get { } //Length: 24
	}

	private bool IsIPv4
	{
		private get { } //Length: 16
	}

	public bool IsIPv4MappedToIPv6
	{
		 get { } //Length: 92
	}

	private bool IsIPv6
	{
		private get { } //Length: 16
	}

	public bool IsIPv6LinkLocal
	{
		 get { } //Length: 60
	}

	public bool IsIPv6Multicast
	{
		 get { } //Length: 52
	}

	public bool IsIPv6SiteLocal
	{
		 get { } //Length: 60
	}

	public bool IsIPv6Teredo
	{
		 get { } //Length: 76
	}

	private uint PrivateAddress
	{
		private get { } //Length: 8
		private set { } //Length: 52
	}

	private uint PrivateScopeId
	{
		private get { } //Length: 8
		private set { } //Length: 52
	}

	public long ScopeId
	{
		 get { } //Length: 80
		 set { } //Length: 176
	}

	private static IPAddress() { }

	internal IPAddress(int newAddress) { }

	public IPAddress(long newAddress) { }

	public IPAddress(Byte[] address, long scopeid) { }

	public IPAddress(ReadOnlySpan<Byte> address, long scopeid) { }

	internal IPAddress(UInt16* numbers, int numbersLength, uint scopeid) { }

	private IPAddress(UInt16[] numbers, uint scopeid) { }

	public IPAddress(Byte[] address) { }

	public IPAddress(ReadOnlySpan<Byte> address) { }

	public virtual bool Equals(object comparand) { }

	internal bool Equals(object comparandObj, bool compareScopeId) { }

	public long get_Address() { }

	public AddressFamily get_AddressFamily() { }

	private bool get_IsIPv4() { }

	public bool get_IsIPv4MappedToIPv6() { }

	private bool get_IsIPv6() { }

	public bool get_IsIPv6LinkLocal() { }

	public bool get_IsIPv6Multicast() { }

	public bool get_IsIPv6SiteLocal() { }

	public bool get_IsIPv6Teredo() { }

	private uint get_PrivateAddress() { }

	private uint get_PrivateScopeId() { }

	public long get_ScopeId() { }

	public Byte[] GetAddressBytes() { }

	public virtual int GetHashCode() { }

	public static long HostToNetworkOrder(long host) { }

	public static int HostToNetworkOrder(int host) { }

	public static short HostToNetworkOrder(short host) { }

	public static bool IsLoopback(IPAddress address) { }

	public IPAddress MapToIPv4() { }

	public IPAddress MapToIPv6() { }

	public static short NetworkToHostOrder(short network) { }

	public static long NetworkToHostOrder(long network) { }

	public static int NetworkToHostOrder(int network) { }

	public static IPAddress Parse(ReadOnlySpan<Char> ipSpan) { }

	public static IPAddress Parse(string ipString) { }

	public void set_Address(long value) { }

	private void set_PrivateAddress(uint value) { }

	private void set_PrivateScopeId(uint value) { }

	public void set_ScopeId(long value) { }

	private static Byte[] ThrowAddressNullException() { }

	public virtual string ToString() { }

	public bool TryFormat(Span<Char> destination, out int charsWritten) { }

	public static bool TryParse(ReadOnlySpan<Char> ipSpan, out IPAddress address) { }

	public static bool TryParse(string ipString, out IPAddress address) { }

	public bool TryWriteBytes(Span<Byte> destination, out int bytesWritten) { }

	private void WriteIPv4Bytes(Span<Byte> destination) { }

	private void WriteIPv6Bytes(Span<Byte> destination) { }

}

