namespace System.Configuration;

[DefaultMember("Item")]
public abstract class ApplicationSettingsBase : SettingsBase, INotifyPropertyChanged
{

	public override event PropertyChangedEventHandler PropertyChanged
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public event SettingChangingEventHandler SettingChanging
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public event SettingsLoadedEventHandler SettingsLoaded
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public event SettingsSavingEventHandler SettingsSaving
	{
		 add { } //Length: 56
		 remove { } //Length: 56
	}

	public virtual SettingsContext Context
	{
		 get { } //Length: 56
	}

	public virtual object Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public virtual SettingsPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public virtual SettingsPropertyValueCollection PropertyValues
	{
		 get { } //Length: 56
	}

	public virtual SettingsProviderCollection Providers
	{
		 get { } //Length: 56
	}

	public string SettingsKey
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected ApplicationSettingsBase() { }

	protected ApplicationSettingsBase(IComponent owner) { }

	protected ApplicationSettingsBase(IComponent owner, string settingsKey) { }

	protected ApplicationSettingsBase(string settingsKey) { }

	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void add_SettingChanging(SettingChangingEventHandler value) { }

	public void add_SettingsLoaded(SettingsLoadedEventHandler value) { }

	public void add_SettingsSaving(SettingsSavingEventHandler value) { }

	public virtual SettingsContext get_Context() { }

	public virtual object get_Item(string propertyName) { }

	public virtual SettingsPropertyCollection get_Properties() { }

	public virtual SettingsPropertyValueCollection get_PropertyValues() { }

	public virtual SettingsProviderCollection get_Providers() { }

	public string get_SettingsKey() { }

	public object GetPreviousVersion(string propertyName) { }

	protected override void OnPropertyChanged(object sender, PropertyChangedEventArgs e) { }

	protected override void OnSettingChanging(object sender, SettingChangingEventArgs e) { }

	protected override void OnSettingsLoaded(object sender, SettingsLoadedEventArgs e) { }

	protected override void OnSettingsSaving(object sender, CancelEventArgs e) { }

	public void Reload() { }

	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	public void remove_SettingChanging(SettingChangingEventHandler value) { }

	public void remove_SettingsLoaded(SettingsLoadedEventHandler value) { }

	public void remove_SettingsSaving(SettingsSavingEventHandler value) { }

	public void Reset() { }

	public virtual void Save() { }

	public virtual void set_Item(string propertyName, object value) { }

	public void set_SettingsKey(string value) { }

	public override void Upgrade() { }

}

