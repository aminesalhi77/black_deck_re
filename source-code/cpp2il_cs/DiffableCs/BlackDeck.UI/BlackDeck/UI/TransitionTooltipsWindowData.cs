namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TransitionTooltipsWindowData : WindowData
{
	[CompilerGenerated]
	private readonly Nullable<ResourceType> <ResourceType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private string <SoftCurrency>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Nullable<MissionTrigger> <MissionTrigger>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <EquipmentSetId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Places>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private IConfigCard <ConfigCard>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <LabelText>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <InfoText>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private UnityAction <InfoCallback>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsHideWhenResourceChange>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsEmptyState>k__BackingField; //Field offset: 0x59
	[CompilerGenerated]
	[Nullable(2)]
	private TopBarItem[] <TopBarItems>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <ShopCategory>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private String[] <ShopPacks>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private string <ConvertCategory>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Nullable(2)]
	private readonly IConfigCardSkin <ConfigCardSkin>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Nullable<ResourceType> <AdNotEnoughResource>k__BackingField; //Field offset: 0x88

	public Nullable<ResourceType> AdNotEnoughResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IConfigCard ConfigCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public IConfigCardSkin ConfigCardSkin
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string ConvertCategory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string EquipmentSetId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UnityAction InfoCallback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string InfoText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsEmptyState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsHideWhenResourceChange
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string LabelText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<MissionTrigger> MissionTrigger
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Places
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<ResourceType> ResourceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ShopCategory
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public String[] ShopPacks
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string SoftCurrency
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public TopBarItem[] TopBarItems
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public TransitionTooltipsWindowData(IConfigCardSkin configCardSkin) { }

	public TransitionTooltipsWindowData() { }

	public TransitionTooltipsWindowData(Nullable<MissionTrigger> missionTrigger = null) { }

	public TransitionTooltipsWindowData(Nullable<MissionTrigger> missionTrigger, string infoText) { }

	public TransitionTooltipsWindowData(Nullable<ResourceType> resourceType = null) { }

	public TransitionTooltipsWindowData(string places, string infoText) { }

	public TransitionTooltipsWindowData(string places, string labelText, string infoText, UnityAction infoCallback) { }

	public TransitionTooltipsWindowData(IConfigCard cardConfig, string infoText) { }

	[CompilerGenerated]
	public Nullable<ResourceType> get_AdNotEnoughResource() { }

	[CompilerGenerated]
	public IConfigCard get_ConfigCard() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public IConfigCardSkin get_ConfigCardSkin() { }

	[CompilerGenerated]
	public string get_ConvertCategory() { }

	[CompilerGenerated]
	public string get_EquipmentSetId() { }

	[CompilerGenerated]
	public UnityAction get_InfoCallback() { }

	[CompilerGenerated]
	public string get_InfoText() { }

	[CompilerGenerated]
	public bool get_IsEmptyState() { }

	[CompilerGenerated]
	public bool get_IsHideWhenResourceChange() { }

	[CompilerGenerated]
	public string get_LabelText() { }

	[CompilerGenerated]
	public Nullable<MissionTrigger> get_MissionTrigger() { }

	[CompilerGenerated]
	public string get_Places() { }

	[CompilerGenerated]
	public Nullable<ResourceType> get_ResourceType() { }

	[CompilerGenerated]
	public string get_ShopCategory() { }

	[CompilerGenerated]
	public String[] get_ShopPacks() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_SoftCurrency() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public TopBarItem[] get_TopBarItems() { }

	[CompilerGenerated]
	public void set_AdNotEnoughResource(Nullable<ResourceType> value) { }

	[CompilerGenerated]
	public void set_ConfigCard(IConfigCard value) { }

	[CompilerGenerated]
	public void set_ConvertCategory(string value) { }

	[CompilerGenerated]
	public void set_EquipmentSetId(string value) { }

	[CompilerGenerated]
	public void set_InfoCallback(UnityAction value) { }

	[CompilerGenerated]
	public void set_InfoText(string value) { }

	[CompilerGenerated]
	public void set_IsEmptyState(bool value) { }

	[CompilerGenerated]
	public void set_IsHideWhenResourceChange(bool value) { }

	[CompilerGenerated]
	public void set_LabelText(string value) { }

	[CompilerGenerated]
	public void set_Places(string value) { }

	[CompilerGenerated]
	public void set_ShopCategory(string value) { }

	[CompilerGenerated]
	public void set_ShopPacks(String[] value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_SoftCurrency(string value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_TopBarItems(TopBarItem[] value) { }

}

