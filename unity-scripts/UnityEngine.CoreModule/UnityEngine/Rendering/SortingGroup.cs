using UnityEngine.Bindings;

namespace UnityEngine.Rendering;

[RequireComponent(typeof(Transform))]
[NativeType(Header = "Runtime/2D/Sorting/SortingGroup.h")]
public sealed class SortingGroup : Behaviour
{
	[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
	internal static int invalidSortingGroupID => 0;

	public string sortingLayerName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int sortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int sortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool sortAtRoot
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal int sortingGroupID => 0;

	internal int sortingGroupOrder => 0;

	internal int index => 0;

	internal uint sortingKey => 0u;

	[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
	public static void UpdateAllSortingGroups()
	{
	}

	[StaticAccessor("SortingGroup", StaticAccessorType.DoubleColon)]
	internal static SortingGroup GetSortingGroupByIndex(int index)
	{
		return null;
	}
}
