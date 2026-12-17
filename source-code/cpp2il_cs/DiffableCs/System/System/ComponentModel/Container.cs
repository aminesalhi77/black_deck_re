namespace System.ComponentModel;

public class Container : IContainer, IDisposable
{
	private class Site : ISite, IServiceProvider
	{
		private IComponent component; //Field offset: 0x10
		private Container container; //Field offset: 0x18
		private string name; //Field offset: 0x20

		public override IComponent Component
		{
			 get { } //Length: 8
		}

		public override IContainer Container
		{
			 get { } //Length: 8
		}

		public override bool DesignMode
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 8
			 set { } //Length: 116
		}

		internal Site(IComponent component, Container container, string name) { }

		public override IComponent get_Component() { }

		public override IContainer get_Container() { }

		public override bool get_DesignMode() { }

		public override string get_Name() { }

		public override object GetService(Type service) { }

		public override void set_Name(string value) { }

	}

	private ISite[] sites; //Field offset: 0x10
	private int siteCount; //Field offset: 0x18
	private ComponentCollection components; //Field offset: 0x20
	private ContainerFilterService filter; //Field offset: 0x28
	private bool checkedFilter; //Field offset: 0x30
	private object syncObj; //Field offset: 0x38

	public override ComponentCollection Components
	{
		 get { } //Length: 976
	}

	public Container() { }

	public override void Add(IComponent component) { }

	public override void Add(IComponent component, string name) { }

	protected override ISite CreateSite(IComponent component, string name) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public override ComponentCollection get_Components() { }

	protected override object GetService(Type service) { }

	public override void Remove(IComponent component) { }

	private void Remove(IComponent component, bool preserveSite) { }

	protected void RemoveWithoutUnsiting(IComponent component) { }

	protected override void ValidateName(IComponent component, string name) { }

}

