namespace UnityEngine.Localization.Components;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class LocalizedAssetEvent : LocalizedAssetBehaviour<TObject, TReference>
{
	[SerializeField]
	private TEvent m_UpdateAsset; //Field offset: 0x0

	public TEvent OnUpdateAsset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalizedAssetEvent`3() { }

	public TEvent get_OnUpdateAsset() { }

	public void set_OnUpdateAsset(TEvent value) { }

	protected virtual void UpdateAsset(TObject localizedAsset) { }

}

