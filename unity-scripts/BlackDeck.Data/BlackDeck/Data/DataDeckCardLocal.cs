using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DataDeckCardLocal : IDataModelCard
{
	public IConfigCard ConfigCard { get; }

	public string Id { get; }

	public string ConfigId { get; }

	public int Rank { get; }

	public int Level { get; set; }

	public int Exp { get; }

	public int Ascension { get; }

	public IReadOnlyList<int> AbilityLevels { get; }

	public IReadOnlyList<IDataModelEquipment> Equipments { get; }

	public bool IsOld => false;

	public string FQTN { get; }

	public int FoilLevel { get; }

	public DataDeckCardLocal(IDataModelCard dataDeckCard)
	{
	}

	public DataDeckCardLocal(IDataContext context, string configId, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, int foilLevel = 0, string cardId = "")
	{
	}
}
