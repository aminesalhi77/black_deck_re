namespace Grpc.Net.Client.Internal;

[NullableContext(1)]
internal interface IOperatingSystem
{

	public bool IsAndroid
	{
		 get { } //Length: 0
	}

	public bool IsBrowser
	{
		 get { } //Length: 0
	}

	public bool IsWindows
	{
		 get { } //Length: 0
	}

	public bool IsWindowsServer
	{
		 get { } //Length: 0
	}

	public Version OSVersion
	{
		 get { } //Length: 0
	}

	public bool get_IsAndroid() { }

	public bool get_IsBrowser() { }

	public bool get_IsWindows() { }

	public bool get_IsWindowsServer() { }

	public Version get_OSVersion() { }

}

