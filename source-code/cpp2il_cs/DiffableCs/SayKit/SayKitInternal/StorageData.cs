namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
internal class StorageData
{
	public string idfv; //Field offset: 0x10
	public bool consetWasGranted; //Field offset: 0x18
	public bool rateAppPopupWasShowed; //Field offset: 0x19
	public string overriddenSystemLanguage; //Field offset: 0x20
	public Dictionary<String, Int32> adsGroupPeriodEnds; //Field offset: 0x28
	public Dictionary<String, Int32> adsGroupPeriodImpressions; //Field offset: 0x30
	public bool isPremium; //Field offset: 0x38

	public StorageData() { }

}

