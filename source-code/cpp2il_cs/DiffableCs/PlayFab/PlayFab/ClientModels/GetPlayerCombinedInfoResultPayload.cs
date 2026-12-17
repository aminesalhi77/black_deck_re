namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetPlayerCombinedInfoResultPayload : PlayFabBaseModel
{
	public UserAccountInfo AccountInfo; //Field offset: 0x10
	public List<CharacterInventory> CharacterInventories; //Field offset: 0x18
	public List<CharacterResult> CharacterList; //Field offset: 0x20
	public PlayerProfileModel PlayerProfile; //Field offset: 0x28
	public List<StatisticValue> PlayerStatistics; //Field offset: 0x30
	public Dictionary<String, String> TitleData; //Field offset: 0x38
	public Dictionary<String, UserDataRecord> UserData; //Field offset: 0x40
	public uint UserDataVersion; //Field offset: 0x48
	public List<ItemInstance> UserInventory; //Field offset: 0x50
	public Dictionary<String, UserDataRecord> UserReadOnlyData; //Field offset: 0x58
	public uint UserReadOnlyDataVersion; //Field offset: 0x60
	public Dictionary<String, Int32> UserVirtualCurrency; //Field offset: 0x68
	public Dictionary<String, VirtualCurrencyRechargeTime> UserVirtualCurrencyRechargeTimes; //Field offset: 0x70

	public GetPlayerCombinedInfoResultPayload() { }

}

