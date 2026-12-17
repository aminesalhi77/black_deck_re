namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ConfigRulesTableRow : IConfigRulesTableRow
{
	[FromCsv("%RulesTableConfig")]
	[SerializeField]
	internal RulesRowType rowType; //Field offset: 0x10
	[FromCsv("TitleColumn_Text")]
	[SerializeField]
	internal string titleColumnText; //Field offset: 0x18
	[FromCsv("MergedTitleColumn_ImageText")]
	[SerializeField]
	internal string mergedTitleColumnImageText; //Field offset: 0x20
	[FromCsv("Column1")]
	[SerializeField]
	internal string column1; //Field offset: 0x28
	[FromCsv("Column2")]
	[SerializeField]
	internal string column2; //Field offset: 0x30
	[FromCsv("Column3")]
	[SerializeField]
	internal string column3; //Field offset: 0x38
	[FromCsv("Column4")]
	[SerializeField]
	internal string column4; //Field offset: 0x40
	[FromCsv("Column5")]
	[SerializeField]
	internal string column5; //Field offset: 0x48
	[FromCsv("Column6")]
	[SerializeField]
	internal string column6; //Field offset: 0x50
	[FromCsv("Column7")]
	[SerializeField]
	internal string column7; //Field offset: 0x58
	[FromCsv("Column8")]
	[SerializeField]
	internal string column8; //Field offset: 0x60
	[FromCsv("Column9")]
	[SerializeField]
	internal string column9; //Field offset: 0x68
	[FromCsv("Column10")]
	[SerializeField]
	internal string column10; //Field offset: 0x70
	private List<String> columns; //Field offset: 0x78

	public override IReadOnlyList<String> Columns
	{
		 get { } //Length: 84
	}

	public override string MergedTitleColumnImageText
	{
		 get { } //Length: 8
	}

	public override RulesRowType RowType
	{
		 get { } //Length: 8
	}

	public override string TitleColumnText
	{
		 get { } //Length: 8
	}

	public ConfigRulesTableRow() { }

	public override IReadOnlyList<String> get_Columns() { }

	public override string get_MergedTitleColumnImageText() { }

	public override RulesRowType get_RowType() { }

	public override string get_TitleColumnText() { }

	public void ValidateColumns() { }

}

