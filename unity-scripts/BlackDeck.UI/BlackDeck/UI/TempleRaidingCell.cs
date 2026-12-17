using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TempleRaidingCell : MonoBehaviour
{
	[SerializeField]
	private Button button;

	private Action<TempleRaidingCell>? _onClickHandler;

	public bool IsVisible => false;

	public Vector2Int Position { get; private set; }

	public RectTransform Rect { get; private set; }

	public event Action<TempleRaidingCell> OnClickHandler
	{
		add
		{
		}
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void Setup(Vector2Int position, Color color, bool isVisible, Action<TempleRaidingCell> onClick)
	{
	}

	public void Hide()
	{
	}

	public void Restore()
	{
	}

	public void ResetElement()
	{
	}

	private void OnClick()
	{
	}
}
