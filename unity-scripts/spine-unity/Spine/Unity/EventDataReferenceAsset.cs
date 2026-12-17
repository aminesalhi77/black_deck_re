using UnityEngine;

namespace Spine.Unity;

[CreateAssetMenu(menuName = "Spine/EventData Reference Asset", order = 100)]
public class EventDataReferenceAsset : ScriptableObject
{
	private const bool QuietSkeletonData = true;

	[SerializeField]
	protected SkeletonDataAsset skeletonDataAsset;

	[SpineEvent(null, "skeletonDataAsset", true, false, false)]
	[SerializeField]
	protected string eventName;

	private EventData eventData;

	public EventData EventData => null;

	public void Initialize()
	{
	}

	public static implicit operator EventData(EventDataReferenceAsset asset)
	{
		return null;
	}
}
