using UnityEngine.Events;

namespace UnityEngine.Localization.Components;

public class LocalizedAssetEvent<TObject, TReference, TEvent> : LocalizedAssetBehaviour<TObject, TReference> where TObject : notnull, Object where TReference : notnull, LocalizedAsset<TObject>, new() where TEvent : notnull, UnityEvent<TObject>, new()
{
	[SerializeField]
	private TEvent m_UpdateAsset;

	public TEvent OnUpdateAsset
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected override void UpdateAsset(TObject localizedAsset)
	{
	}
}
