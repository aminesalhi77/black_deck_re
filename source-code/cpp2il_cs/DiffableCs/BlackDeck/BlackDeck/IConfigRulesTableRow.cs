namespace BlackDeck;

[NullableContext(1)]
public interface IConfigRulesTableRow
{

	public IReadOnlyList<String> Columns
	{
		 get { } //Length: 0
	}

	public string MergedTitleColumnImageText
	{
		 get { } //Length: 0
	}

	public RulesRowType RowType
	{
		 get { } //Length: 0
	}

	public string TitleColumnText
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_Columns() { }

	public string get_MergedTitleColumnImageText() { }

	public RulesRowType get_RowType() { }

	public string get_TitleColumnText() { }

}

