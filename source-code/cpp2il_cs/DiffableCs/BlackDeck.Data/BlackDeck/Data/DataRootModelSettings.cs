namespace BlackDeck.Data;

[ProtoContract]
public class DataRootModelSettings : DataRootModelBase, IDataModelSettings
{
	[JsonProperty("DontShowSacrificeCard3Stars")]
	public bool DontShowSacrificeCard3Stars; //Field offset: 0x10
	[JsonProperty("DontShowSacrificeCardWithEquipments")]
	public bool DontShowSacrificeCardWithEquipments; //Field offset: 0x11
	[JsonProperty("DontShowPossibleUseCardInFuse")]
	public bool DontShowPossibleUseCardInFuse; //Field offset: 0x12
	[JsonProperty("DontShowSacrificeCardWithFoil")]
	public bool DontShowSacrificeCardWithFoil; //Field offset: 0x13
	[JsonProperty("IsUsingFastSacrificeRareCards")]
	public bool IsUsingFastSacrificeRareCards; //Field offset: 0x14
	[JsonProperty("IsUsingFastSacrificeEpicCards")]
	public bool IsUsingFastSacrificeEpicCards; //Field offset: 0x15
	[JsonProperty("IsPriorityFastSacrificeBrews")]
	public bool IsPriorityFastSacrificeBrews; //Field offset: 0x16
	[JsonProperty("DontShowSacrificeCardTrait")]
	public bool DontShowSacrificeCardTrait; //Field offset: 0x17
	[JsonProperty("DontShowSacrificeCardSkins")]
	public bool DontShowSacrificeCardSkins; //Field offset: 0x18
	[JsonProperty("EquipmentUpgradeOption")]
	public int EquipmentUpgradeOption; //Field offset: 0x1C

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.DontShowPossibleUseCardInFuse
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.DontShowSacrificeCard3Stars
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.DontShowSacrificeCardSkins
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.DontShowSacrificeCardTrait
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.DontShowSacrificeCardWithEquipments
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.DontShowSacrificeCardWithFoil
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelSettings.EquipmentUpgradeOption
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.IsPriorityFastSacrificeBrews
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.IsUsingFastSacrificeEpicCards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelSettings.IsUsingFastSacrificeRareCards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "DontShowPossibleUseCardInFuse")]
	public bool DontShowPossibleUseCardInFuseProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "DontShowSacrificeCard3Stars")]
	public bool DontShowSacrificeCard3StarsProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "DontShowSacrificeCardSkins")]
	public bool DontShowSacrificeCardSkinsProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "DontShowSacrificeCardTrait")]
	public bool DontShowSacrificeCardTraitProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "DontShowSacrificeCardWithEquipments")]
	public bool DontShowSacrificeCardWithEquipmentsProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "DontShowSacrificeCardWithFoil")]
	public bool DontShowSacrificeCardWithFoilProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "EquipmentUpgradeOption")]
	public int EquipmentUpgradeOptionProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "IsPriorityFastSacrificeBrews")]
	public bool IsPriorityFastSacrificeBrewsProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "IsUsingFastSacrificeEpicCards")]
	public bool IsUsingFastSacrificeEpicCardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "IsUsingFastSacrificeRareCards")]
	public bool IsUsingFastSacrificeRareCardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public DataRootModelSettings() { }

	private override bool BlackDeck.IDataModelSettings.get_DontShowPossibleUseCardInFuse() { }

	private override bool BlackDeck.IDataModelSettings.get_DontShowSacrificeCard3Stars() { }

	private override bool BlackDeck.IDataModelSettings.get_DontShowSacrificeCardSkins() { }

	private override bool BlackDeck.IDataModelSettings.get_DontShowSacrificeCardTrait() { }

	private override bool BlackDeck.IDataModelSettings.get_DontShowSacrificeCardWithEquipments() { }

	private override bool BlackDeck.IDataModelSettings.get_DontShowSacrificeCardWithFoil() { }

	private override int BlackDeck.IDataModelSettings.get_EquipmentUpgradeOption() { }

	private override bool BlackDeck.IDataModelSettings.get_IsPriorityFastSacrificeBrews() { }

	private override bool BlackDeck.IDataModelSettings.get_IsUsingFastSacrificeEpicCards() { }

	private override bool BlackDeck.IDataModelSettings.get_IsUsingFastSacrificeRareCards() { }

	public bool get_DontShowPossibleUseCardInFuseProto() { }

	public bool get_DontShowSacrificeCard3StarsProto() { }

	public bool get_DontShowSacrificeCardSkinsProto() { }

	public bool get_DontShowSacrificeCardTraitProto() { }

	public bool get_DontShowSacrificeCardWithEquipmentsProto() { }

	public bool get_DontShowSacrificeCardWithFoilProto() { }

	public int get_EquipmentUpgradeOptionProto() { }

	public bool get_IsPriorityFastSacrificeBrewsProto() { }

	public bool get_IsUsingFastSacrificeEpicCardsProto() { }

	public bool get_IsUsingFastSacrificeRareCardsProto() { }

	public void set_DontShowPossibleUseCardInFuseProto(bool value) { }

	public void set_DontShowSacrificeCard3StarsProto(bool value) { }

	public void set_DontShowSacrificeCardSkinsProto(bool value) { }

	public void set_DontShowSacrificeCardTraitProto(bool value) { }

	public void set_DontShowSacrificeCardWithEquipmentsProto(bool value) { }

	public void set_DontShowSacrificeCardWithFoilProto(bool value) { }

	public void set_EquipmentUpgradeOptionProto(int value) { }

	public void set_IsPriorityFastSacrificeBrewsProto(bool value) { }

	public void set_IsUsingFastSacrificeEpicCardsProto(bool value) { }

	public void set_IsUsingFastSacrificeRareCardsProto(bool value) { }

}

