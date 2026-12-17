using UnityEngine;
using UnityEngine.UI;

public class StageDifficultView : MonoBehaviour
{
	[SerializeField]
	private Image[] _skullDifficulty;

	[SerializeField]
	private Image[] _circle;

	[SerializeField]
	private Color _openColor;

	[SerializeField]
	private Color _closeColor;

	public int SkullCount;

	public void ShowMaxOpenDiff(int diff, bool isSelected)
	{
	}
}
