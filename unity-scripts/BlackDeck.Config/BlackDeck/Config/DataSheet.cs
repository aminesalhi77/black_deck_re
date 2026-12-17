using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSheet : IDataSheet
{
	[SerializeField]
	private string name;

	[SerializeField]
	private string tableID;

	[SerializeField]
	private string contentsSheetID;

	public string Name => null;

	public string TableID => null;

	public string ContentsSheetID => null;

	public DataSheet(string name, string tableID, string contentsSheetID)
	{
	}
}
