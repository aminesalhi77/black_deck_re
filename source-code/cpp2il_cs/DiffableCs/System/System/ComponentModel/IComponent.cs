namespace System.ComponentModel;

[ComVisible(True)]
[RootDesignerSerializer("System.ComponentModel.Design.Serialization.RootCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", True)]
[TypeConverter(typeof(ComponentConverter))]
public interface IComponent : IDisposable
{

	public event EventHandler Disposed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public ISite Site
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Disposed(EventHandler value) { }

	public ISite get_Site() { }

	[CompilerGenerated]
	public void remove_Disposed(EventHandler value) { }

	public void set_Site(ISite value) { }

}

