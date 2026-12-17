namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class Member : PlayFabBaseModel
{
	public Dictionary<String, String> MemberData; //Field offset: 0x10
	public EntityKey MemberEntity; //Field offset: 0x18
	public string PubSubConnectionHandle; //Field offset: 0x20

	public Member() { }

}

