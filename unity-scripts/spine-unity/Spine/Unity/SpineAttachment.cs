namespace Spine.Unity;

public class SpineAttachment : SpineAttributeBase
{
	public bool returnAttachmentPath;

	public bool currentSkinOnly;

	public bool placeholdersOnly;

	public string skinField;

	public string slotField;

	public SpineAttachment(bool currentSkinOnly = true, bool returnAttachmentPath = false, bool placeholdersOnly = false, string slotField = "", string dataField = "", string skinField = "", bool includeNone = true, bool fallbackToTextField = false)
	{
	}
}
