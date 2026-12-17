using System;
using BlackDeck.UI;

namespace BlackDeck.Features;

public sealed class UniversalShopInfo
{
	public string IconKey { get; }

	public string LabelKey { get; }

	public Func<bool> IsLocked { get; }

	public bool OpenSecondaryBeforeUniversal { get; }

	public Func<IBaseWindow>? OpenSecondary { get; }

	public UniversalShopInfo(string iconKey, string labelKey, Func<bool> isLocked, bool openSecondaryBeforeUniversal, Func<IBaseWindow>? openSecondary)
	{
	}
}
