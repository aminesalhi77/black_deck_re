using System.Collections.Generic;

namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Scrollrect Occlusion")]
public class UI_ScrollRectOcclusion : MonoBehaviour
{
	public bool InitByUser;

	private bool _initialised;

	private ScrollRect _scrollRect;

	private ContentSizeFitter _contentSizeFitter;

	private VerticalLayoutGroup _verticalLayoutGroup;

	private HorizontalLayoutGroup _horizontalLayoutGroup;

	private GridLayoutGroup _gridLayoutGroup;

	private bool _isVertical;

	private bool _isHorizontal;

	private float _disableMarginX;

	private float _disableMarginY;

	private bool _hasDisabledGridComponents;

	private List<RectTransform> _items;

	private bool _reset;

	private void Awake()
	{
	}

	public void Init()
	{
	}

	private void ToggleGridComponents(bool toggle)
	{
	}

	public void OnScroll(Vector2 pos)
	{
	}

	public void SetDirty()
	{
	}

	private void LateUpdate()
	{
	}
}
