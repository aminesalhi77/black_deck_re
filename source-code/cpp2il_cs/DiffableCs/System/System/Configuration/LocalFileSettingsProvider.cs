namespace System.Configuration;

public class LocalFileSettingsProvider : SettingsProvider, IApplicationSettingsProvider
{

	public virtual string ApplicationName
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public LocalFileSettingsProvider() { }

	public virtual string get_ApplicationName() { }

	public override SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property) { }

	public virtual SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection properties) { }

	public virtual void Initialize(string name, NameValueCollection values) { }

	public override void Reset(SettingsContext context) { }

	public virtual void set_ApplicationName(string value) { }

	public virtual void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection values) { }

	public override void Upgrade(SettingsContext context, SettingsPropertyCollection properties) { }

}

