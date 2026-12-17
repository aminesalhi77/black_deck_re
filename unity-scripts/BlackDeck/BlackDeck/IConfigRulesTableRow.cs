using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigRulesTableRow
{
	ConfigEnums.RulesRowType RowType { get; }

	string TitleColumnText { get; }

	string MergedTitleColumnImageText { get; }

	IReadOnlyList<string> Columns { get; }
}
