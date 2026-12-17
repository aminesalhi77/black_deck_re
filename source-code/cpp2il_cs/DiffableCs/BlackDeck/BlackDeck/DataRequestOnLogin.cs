namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestOnLogin : BaseRequest<DataRequestOnLogin, DataResultOnLogin>
{
	public LoginSourceType SourceType; //Field offset: 0x48
	public IAuthProvider Provider; //Field offset: 0x50
	public bool Created; //Field offset: 0x58

	[JsonConstructor]
	public DataRequestOnLogin() { }

	public DataRequestOnLogin(LoginSourceType sourceType, IAuthProvider provider, bool created) { }

}

