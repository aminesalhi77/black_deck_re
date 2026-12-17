using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelGuildFragments
{
	bool IsHelpRequestCooldown { get; }

	bool IsFragmentDonateCooldown { get; }

	string FragmentHelpMessageId { get; }

	string FragmentHelpCardId { get; }

	long FragmentHelpTime { get; }

	long FragmentHelpTimeout { get; }

	IReadOnlyDictionary<string, int> FragmentHelpDonation { get; }

	IReadOnlyDictionary<string, IDataModelGuildsDonation> FragmentOfflineHelpDonation { get; }
}
