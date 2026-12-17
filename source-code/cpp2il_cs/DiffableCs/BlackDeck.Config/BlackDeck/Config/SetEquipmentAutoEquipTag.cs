namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal sealed class SetEquipmentAutoEquipTag : IConfigSetEquipmentAutoEquipTag
{
	[SerializeField]
	private string tag; //Field offset: 0x10
	[SerializeField]
	private float weight; //Field offset: 0x18

	private override string BlackDeck.IConfigSetEquipmentAutoEquipTag.Tag
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigSetEquipmentAutoEquipTag.Weight
	{
		private get { } //Length: 8
	}

	public SetEquipmentAutoEquipTag() { }

	private override string BlackDeck.IConfigSetEquipmentAutoEquipTag.get_Tag() { }

	private override float BlackDeck.IConfigSetEquipmentAutoEquipTag.get_Weight() { }

}

