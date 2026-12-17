namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class LootPackageConfig : ILootPackage, ISerializationCallbackReceiver
{
	[FromCsv("Package")]
	[SerializeField]
	internal string id; //Field offset: 0x10
	[FromCsv("Name")]
	[SerializeField]
	internal string name; //Field offset: 0x18
	[FromCsv("Description")]
	[SerializeField]
	internal string description; //Field offset: 0x20
	[FromCsv("Icon")]
	[SerializeField]
	internal string icon; //Field offset: 0x28
	[FromCsv("AdditionalIcon")]
	[SerializeField]
	internal string additionalIcon; //Field offset: 0x30
	[FromCsv("SortPriority")]
	[SerializeField]
	internal int sortPriority; //Field offset: 0x38
	[FromCsv("Color")]
	[SerializeField]
	internal Color color; //Field offset: 0x3C
	[FromCsv("Group mode")]
	[SerializeField]
	internal LootGroupType groupMode; //Field offset: 0x4C
	[HideInInspector]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[SerializeField]
	internal String[] itemGroupRaw; //Field offset: 0x50
	[SerializeField]
	private GameItemGroup gameItemGroup; //Field offset: 0x58

	public override string AdditionalIcon
	{
		 get { } //Length: 8
	}

	private override Color BlackDeck.ILootPackage.Color
	{
		private get { } //Length: 12
	}

	private override string BlackDeck.ILootPackage.Description
	{
		private get { } //Length: 8
	}

	private override IGameItemGroup BlackDeck.ILootPackage.GameItemGroup
	{
		private get { } //Length: 8
	}

	private override LootGroupType BlackDeck.ILootPackage.GroupMode
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.ILootPackage.Icon
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.ILootPackage.Id
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.ILootPackage.Name
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.ILootPackage.SortPriority
	{
		private get { } //Length: 8
	}

	public LootPackageConfig() { }

	private override Color BlackDeck.ILootPackage.get_Color() { }

	private override string BlackDeck.ILootPackage.get_Description() { }

	private override IGameItemGroup BlackDeck.ILootPackage.get_GameItemGroup() { }

	private override LootGroupType BlackDeck.ILootPackage.get_GroupMode() { }

	private override string BlackDeck.ILootPackage.get_Icon() { }

	private override string BlackDeck.ILootPackage.get_Id() { }

	private override string BlackDeck.ILootPackage.get_Name() { }

	private override int BlackDeck.ILootPackage.get_SortPriority() { }

	public override string get_AdditionalIcon() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void ParseGameItemGroup(String[] value) { }

}

