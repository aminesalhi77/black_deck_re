namespace UnityEngine.ResourceManagement.Util;

[NullableContext(1)]
public interface IObjectInitializationDataProvider
{

	public string Name
	{
		 get { } //Length: 0
	}

	public ObjectInitializationData CreateObjectInitializationData() { }

	public string get_Name() { }

}

