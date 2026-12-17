namespace BlackDeck;

public interface IDataModelEquipmentAttribute
{
	EquipmentAttributeType Type { get; }

	int Level { get; }

	float Value { get; }

	string NameLoc { get; }

	string NameShortLoc { get; }

	bool IsPercent { get; }
}
