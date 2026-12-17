namespace BlackDeck;

public class NetworkMailResponse : INetworkResult
{
	[Nullable(1)]
	public List<NetworkMail> Mails; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsOk>k__BackingField; //Field offset: 0x18

	public override bool IsOk
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public NetworkMailResponse() { }

	[CompilerGenerated]
	public override bool get_IsOk() { }

	[CompilerGenerated]
	public void set_IsOk(bool value) { }

}

