namespace BlackDeck.Editor.Login;

[Nullable(0)]
[NullableContext(1)]
public class AccountData : ScriptableObject
{
	public string Id; //Field offset: 0x18
	public string Comment; //Field offset: 0x20
	public string Version; //Field offset: 0x28
	public AccountDetails Details; //Field offset: 0x30

	public AccountData() { }

}

