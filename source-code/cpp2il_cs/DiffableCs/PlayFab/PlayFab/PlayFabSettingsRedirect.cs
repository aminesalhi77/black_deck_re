namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
internal class PlayFabSettingsRedirect : PlayFabApiSettings
{
	private readonly Func<PlayFabSharedSettings> GetSO; //Field offset: 0x38

	public virtual bool DisableDeviceInfo
	{
		 get { } //Length: 156
		 set { } //Length: 156
	}

	public virtual bool DisableFocusTimeCollection
	{
		 get { } //Length: 156
		 set { } //Length: 156
	}

	public virtual string ProductionEnvironmentUrl
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	public virtual string TitleId
	{
		 get { } //Length: 156
		 set { } //Length: 172
	}

	internal virtual string VerticalName
	{
		internal get { } //Length: 156
		internal set { } //Length: 172
	}

	public PlayFabSettingsRedirect(Func<PlayFabSharedSettings> getSO) { }

	public virtual bool get_DisableDeviceInfo() { }

	public virtual bool get_DisableFocusTimeCollection() { }

	public virtual string get_ProductionEnvironmentUrl() { }

	public virtual string get_TitleId() { }

	internal virtual string get_VerticalName() { }

	public virtual void set_DisableDeviceInfo(bool value) { }

	public virtual void set_DisableFocusTimeCollection(bool value) { }

	public virtual void set_ProductionEnvironmentUrl(string value) { }

	public virtual void set_TitleId(string value) { }

	internal virtual void set_VerticalName(string value) { }

}

