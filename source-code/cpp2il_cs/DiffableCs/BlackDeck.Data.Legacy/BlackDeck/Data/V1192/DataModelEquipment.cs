namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public class DataModelEquipment
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"type", "level", "value"})]
		public static Func<ValueTuple`3<EquipmentAttributeType, Int32, Single>, EquipmentAttributeType> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal EquipmentAttributeType <.ctor>b__9_0(ValueTuple<EquipmentAttributeType, Int32, Single> a) { }

	}

	[JsonProperty("i")]
	public string SetId; //Field offset: 0x10
	[JsonProperty("s")]
	public EquipmentSlot Slot; //Field offset: 0x18
	[JsonProperty("r")]
	public EquipmentRarity Rarity; //Field offset: 0x1C
	[JsonProperty("ra")]
	public int Rank; //Field offset: 0x20
	[JsonProperty("l")]
	public int Level; //Field offset: 0x24
	[JsonProperty("o")]
	public bool IsOld; //Field offset: 0x28
	[JsonProperty("a")]
	public string IdAttributeConfig; //Field offset: 0x30
	[JsonProperty("t")]
	public List<EquipmentAttributeType> AttributeTypes; //Field offset: 0x38

	[JsonConstructor]
	public DataModelEquipment() { }

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<ValueTuple`3<EquipmentAttributeType, Int32, Single>> attributes, string idAttributeConfig) { }

	public DataModelEquipment(string setId, EquipmentSlot slot, EquipmentRarity rarity, int rank, int level, List<EquipmentAttributeType> attributeTypes, bool isOld, string idAttributeConfig) { }

}

