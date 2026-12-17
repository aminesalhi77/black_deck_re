using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SRDebugger.UI.Other;

[RequireComponent(typeof(RectTransform))]
[ExecuteAlways]
public class FloatOverElement : UIBehaviour, ILayoutSelfController, ILayoutController
{
	public RectTransform CopyFrom;

	private DrivenRectTransformTracker _tracker;

	private void Copy()
	{
	}

	public void SetLayoutHorizontal()
	{
	}

	public void SetLayoutVertical()
	{
	}
}
