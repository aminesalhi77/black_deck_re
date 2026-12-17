namespace PlayFab.ClientModels;

public class VirtualCurrencyRechargeTime : PlayFabBaseModel
{
	public int RechargeMax; //Field offset: 0x10
	public DateTime RechargeTime; //Field offset: 0x18
	public int SecondsToRecharge; //Field offset: 0x20

	public VirtualCurrencyRechargeTime() { }

}

