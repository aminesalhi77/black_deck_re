using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ConfigRulesTableRow : IConfigRulesTableRow
{
	[SerializeField]
	[FromCsv("%RulesTableConfig")]
	internal ConfigEnums.RulesRowType rowType;

	[FromCsv("TitleColumn_Text")]
	[SerializeField]
	internal string titleColumnText;

	[FromCsv("MergedTitleColumn_ImageText")]
	[SerializeField]
	internal string mergedTitleColumnImageText;

	[SerializeField]
	[FromCsv("Column1")]
	internal string column1;

	[SerializeField]
	[FromCsv("Column2")]
	internal string column2;

	[SerializeField]
	[FromCsv("Column3")]
	internal string column3;

	[SerializeField]
	[FromCsv("Column4")]
	internal string column4;

	[FromCsv("Column5")]
	[SerializeField]
	internal string column5;

	[FromCsv("Column6")]
	[SerializeField]
	internal string column6;

	[FromCsv("Column7")]
	[SerializeField]
	internal string column7;

	[FromCsv("Column8")]
	[SerializeField]
	internal string column8;

	[FromCsv("Column9")]
	[SerializeField]
	internal string column9;

	[FromCsv("Column10")]
	[SerializeField]
	internal string column10;

	private List<string> columns;

	public ConfigEnums.RulesRowType RowType => ConfigEnums.RulesRowType.None;

	public string TitleColumnText => null;

	public string MergedTitleColumnImageText => null;

	public IReadOnlyList<string> Columns => null;

	public void ValidateColumns()
	{
	}
}
