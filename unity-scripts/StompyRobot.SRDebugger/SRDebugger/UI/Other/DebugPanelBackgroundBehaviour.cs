using SRF;
using SRF.UI;
using UnityEngine;

namespace SRDebugger.UI.Other;

[RequireComponent(typeof(StyleComponent))]
public class DebugPanelBackgroundBehaviour : SRMonoBehaviour
{
	private StyleComponent _styleComponent;

	public string TransparentStyleKey;

	[SerializeField]
	private StyleSheet _styleSheet;

	private void Awake()
	{
	}
}
