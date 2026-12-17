namespace System.Net;

public class DownloadProgressChangedEventArgs : ProgressChangedEventArgs
{
	[CompilerGenerated]
	private readonly long <BytesReceived>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <TotalBytesToReceive>k__BackingField; //Field offset: 0x28

	public long BytesReceived
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public long TotalBytesToReceive
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal DownloadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesReceived, long totalBytesToReceive) { }

	internal DownloadProgressChangedEventArgs() { }

	[CompilerGenerated]
	public long get_BytesReceived() { }

	[CompilerGenerated]
	public long get_TotalBytesToReceive() { }

}

