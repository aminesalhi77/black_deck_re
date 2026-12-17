namespace AppleAuth.Native;

[Nullable(0)]
[NullableContext(1)]
internal class PasswordCredential : IPasswordCredential, ICredential, ISerializationCallbackReceiver
{
	public string _user; //Field offset: 0x10
	public string _password; //Field offset: 0x18

	public override string Password
	{
		 get { } //Length: 8
	}

	public override string User
	{
		 get { } //Length: 8
	}

	public PasswordCredential() { }

	public override string get_Password() { }

	public override string get_User() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

