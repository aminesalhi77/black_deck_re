using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelCard
{
	IConfigCard ConfigCard { get; }

	string Id { get; }

	string ConfigId { get; }

	int Rank { get; }

	int Level { get; }

	int Exp { get; }

	int Ascension { get; }

	IReadOnlyList<int> AbilityLevels { get; }

	IReadOnlyList<IDataModelEquipment> Equipments { get; }

	bool IsOld { get; }

	int FoilLevel { get; }

	string FQTN { get; }
}
