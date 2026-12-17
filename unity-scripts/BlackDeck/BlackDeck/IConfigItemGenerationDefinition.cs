using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigItemGenerationDefinition
{
	string Id { get; }

	string SlotKey { get; }

	string SetIdKey { get; }

	string RarityKey { get; }

	string RankKey { get; }

	string PrimaryStatKey { get; }

	IReadOnlyList<string> Stats { get; }
}
