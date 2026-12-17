using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck;

public class WarningPopUpControllerWindowData : WindowData
{
	public string Label { get; }

	public string Info { get; }

	public bool Localize { get; }

	public int Offset { get; }

	public bool CloseEverywhere { get; }

	public List<WarningPopUpControllerBTN> BTNs { get; }

	public IReadOnlyList<IDataModelItem> Items { get; }

	public bool IsNeedHide { get; }

	public WarningPopUpControllerWindowData(string label, string info, bool localize, List<WarningPopUpControllerBTN> BTNs, int offset = 0, IReadOnlyList<IDataModelItem> items = null, bool closeEverywhere = false, bool isNeedHide = true)
	{
	}
}
