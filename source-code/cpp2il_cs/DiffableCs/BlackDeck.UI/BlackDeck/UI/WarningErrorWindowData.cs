namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WarningErrorWindowData : WindowData
{
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <CloseEverywhere>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <MailKey>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <MailValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsCreateNewAccount>k__BackingField; //Field offset: 0x30

	public bool CloseEverywhere
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsCreateNewAccount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string MailKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string MailValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WarningErrorWindowData(string key, bool closeEverywhere = false, string mailKey = "", string mailValue = "", bool isCreateNewAccount = false) { }

	[CompilerGenerated]
	public bool get_CloseEverywhere() { }

	[CompilerGenerated]
	public bool get_IsCreateNewAccount() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public string get_MailKey() { }

	[CompilerGenerated]
	public string get_MailValue() { }

}

