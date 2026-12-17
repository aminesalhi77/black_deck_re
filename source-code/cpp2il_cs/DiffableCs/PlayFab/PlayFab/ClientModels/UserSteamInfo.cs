namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class UserSteamInfo : PlayFabBaseModel
{
	public Nullable<TitleActivationStatus> SteamActivationStatus; //Field offset: 0x10
	public string SteamCountry; //Field offset: 0x18
	public Nullable<Currency> SteamCurrency; //Field offset: 0x20
	public string SteamId; //Field offset: 0x28
	public string SteamName; //Field offset: 0x30

	public UserSteamInfo() { }

}

