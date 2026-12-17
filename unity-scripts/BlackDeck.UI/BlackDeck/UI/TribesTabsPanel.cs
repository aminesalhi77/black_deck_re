using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class TribesTabsPanel : TabsPanel
{
	[SerializeField]
	private int lineCapacity;

	private IconTab[]? _tribeTabs;

	public override void Setup()
	{
	}

	public void SetupTribeTabs()
	{
	}

	private void UpdateLayout()
	{
	}
}
