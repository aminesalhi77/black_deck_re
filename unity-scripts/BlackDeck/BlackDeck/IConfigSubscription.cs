namespace BlackDeck;

public interface IConfigSubscription
{
	string Id { get; }

	int Priority { get; }

	string Icon { get; }

	string PurchaseOption1 { get; }

	string PurchaseOption2 { get; }

	bool IsInstantBattles { get; }

	bool IsExclusiveAvatar { get; }

	bool IsPremiumLabel { get; }

	int SkipTicketsPerDay { get; }

	int AdTicketsPerDay { get; }

	int FreeChipFactor { get; }

	float CoinsBoost { get; }

	float XpBoost { get; }

	float GuildCoinBoost { get; }

	float FragmentRequestsBoost { get; }

	float StaminaRegenerationBoost { get; }
}
