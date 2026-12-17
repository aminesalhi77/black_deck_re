namespace System.Configuration;

[ComVisible(False)]
public interface IConfigurationSystem
{

	public object GetConfig(string configKey) { }

	public void Init() { }

}

