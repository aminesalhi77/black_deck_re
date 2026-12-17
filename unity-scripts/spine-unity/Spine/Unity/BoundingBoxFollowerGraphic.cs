using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[HelpURL("http://esotericsoftware.com/spine-unity#BoundingBoxFollowerGraphic")]
[ExecuteAlways]
public class BoundingBoxFollowerGraphic : MonoBehaviour
{
	internal static bool DebugMessages;

	public SkeletonGraphic skeletonGraphic;

	[SpineSlot(null, "skeletonGraphic", true, true, false)]
	public string slotName;

	public bool isTrigger;

	public bool usedByEffector;

	public bool usedByComposite;

	public bool clearStateOnDisable;

	private Slot slot;

	private BoundingBoxAttachment currentAttachment;

	private string currentAttachmentName;

	private PolygonCollider2D currentCollider;

	public readonly Dictionary<BoundingBoxAttachment, PolygonCollider2D> colliderTable;

	public readonly Dictionary<BoundingBoxAttachment, string> nameTable;

	public Slot Slot => null;

	public BoundingBoxAttachment CurrentAttachment => null;

	public string CurrentAttachmentName => null;

	public PolygonCollider2D CurrentCollider => null;

	public bool IsTrigger => false;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void HandleRebuild(SkeletonGraphic sr)
	{
	}

	public void Initialize(bool overwrite = false)
	{
	}

	private void AddCollidersForSkin(Skin skin, int slotIndex, PolygonCollider2D[] previousColliders, float scale, ref int collidersCount)
	{
	}

	private void OnDisable()
	{
	}

	public void ClearState()
	{
	}

	private void DisposeExcessCollidersAfter(int requiredCount)
	{
	}

	private void LateUpdate()
	{
	}

	private void MatchAttachment(Attachment attachment)
	{
	}
}
