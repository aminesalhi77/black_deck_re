namespace System.Configuration;

public interface IConfigurationSectionHandler
{

	public object Create(object parent, object configContext, XmlNode section) { }

}

