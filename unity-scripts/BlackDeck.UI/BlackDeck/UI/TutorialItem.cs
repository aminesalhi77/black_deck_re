using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TutorialItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, IPointerExitHandler
{
	private static readonly List<TutorialItem> _Items;

	[SerializeField]
	protected string id;

	[SerializeField]
	protected ConfigEnums.TutorialBacklightType type;

	[SerializeField]
	protected ButtonController targetButton;

	[SerializeField]
	protected Button targetButtonUnity;

	[SerializeField]
	protected RectTransform targetTransform;

	[SerializeField]
	protected RectTransform targetButtonTransform;

	[Space]
	[SerializeField]
	protected List<Behaviour> tutorialObjects;

	[SerializeField]
	protected List<Canvas> canvases;

	private List<int> canvasesOrder;

	private bool _targetButtonOriginalState;

	private bool _canInteract;

	private Canvas _upCanvas;

	private bool _removeCanvas;

	private bool _wasCanvas;

	private IConfigTutorialItem _item;

	private Sprite _spriteOriginal;

	private string _name;

	public static IReadOnlyList<TutorialItem> Items => null;

	public RectTransform TargetTransform => null;

	public ConfigEnums.TutorialBacklightType Type => ConfigEnums.TutorialBacklightType.None;

	public virtual string Id => null;

	public ButtonController TargetButton => null;

	public RectTransform TargetButtonTransform => null;

	public bool IsActive { get; private set; }

	public static void ItemsClear()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public virtual void Activate(IConfigTutorialItem item, bool canInteract, int order)
	{
	}

	public virtual void Deactivate()
	{
	}

	public void RemoveCanvas()
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public void CheckRemoveCanvas()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}
}
