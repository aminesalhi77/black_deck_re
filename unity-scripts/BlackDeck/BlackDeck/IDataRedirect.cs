using System.Collections.Generic;

namespace BlackDeck;

public interface IDataRedirect
{
	ConfigEnums.RedirectZone RedirectZone { get; }

	IReadOnlyList<ConfigEnums.RedirectType> RedirectTypes { get; }
}
