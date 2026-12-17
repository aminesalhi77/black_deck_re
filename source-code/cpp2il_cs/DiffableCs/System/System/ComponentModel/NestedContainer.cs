namespace System.ComponentModel;

public class NestedContainer : Container, INestedContainer, IContainer, IDisposable
{
	private class Site : INestedSite, ISite, IServiceProvider
	{
		private string _name; //Field offset: 0x10
		[CompilerGenerated]
		private readonly IComponent <Component>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly IContainer <Container>k__BackingField; //Field offset: 0x20

		public override IComponent Component
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override IContainer Container
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public override bool DesignMode
		{
			 get { } //Length: 464
		}

		public override string FullName
		{
			 get { } //Length: 256
		}

		public override string Name
		{
			 get { } //Length: 8
			 set { } //Length: 200
		}

		internal Site(IComponent component, NestedContainer container, string name) { }

		[CompilerGenerated]
		public override IComponent get_Component() { }

		[CompilerGenerated]
		public override IContainer get_Container() { }

		public override bool get_DesignMode() { }

		public override string get_FullName() { }

		public override string get_Name() { }

		public override object GetService(Type service) { }

		public override void set_Name(string value) { }

	}

	[CompilerGenerated]
	private readonly IComponent <Owner>k__BackingField; //Field offset: 0x40

	public override IComponent Owner
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected override string OwnerName
	{
		 get { } //Length: 628
	}

	public NestedContainer(IComponent owner) { }

	protected virtual ISite CreateSite(IComponent component, string name) { }

	protected virtual void Dispose(bool disposing) { }

	[CompilerGenerated]
	public override IComponent get_Owner() { }

	protected override string get_OwnerName() { }

	protected virtual object GetService(Type service) { }

	private void OnOwnerDisposed(object sender, EventArgs e) { }

}

