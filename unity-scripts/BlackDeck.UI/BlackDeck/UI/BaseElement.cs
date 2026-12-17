using UnityEngine;

namespace BlackDeck.UI;

public class BaseElement : MonoBehaviour, IBaseElement, ICreatable
{
	private bool _isCreate;

	private RectTransform _rect;

	public bool IsCreate => false;

	public RectTransform Rect
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	protected virtual void Awake()
	{
	}

	public virtual void OnCreate()
	{
	}

	protected void SetRect()
	{
	}

	public override string ToString()
	{
		return null;
	}

	public virtual void SetName(string value)
	{
	}

	public virtual void ResetElement()
	{
	}
}
