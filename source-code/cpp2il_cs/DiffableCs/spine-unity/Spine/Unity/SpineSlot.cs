namespace Spine.Unity;

public class SpineSlot : SpineAttributeBase
{
	public bool containsBoundingBoxes; //Field offset: 0x22

	[NullableContext(1)]
	public SpineSlot(string startsWith = "", string dataField = "", bool containsBoundingBoxes = false, bool includeNone = true, bool fallbackToTextField = false) { }

}

