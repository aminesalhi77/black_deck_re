namespace UnityEngine.Localization.Settings;

[NullableContext(1)]
public interface ITableProvider
{

	public AsyncOperationHandle<TTable> ProvideTableAsync(string tableCollectionName, Locale locale) { }

}

