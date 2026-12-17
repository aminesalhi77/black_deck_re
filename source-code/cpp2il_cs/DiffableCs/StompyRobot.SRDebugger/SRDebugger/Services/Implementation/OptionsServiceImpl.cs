namespace SRDebugger.Services.Implementation;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(IOptionsService))]
public sealed class OptionsServiceImpl : IOptionsService
{
	[Nullable(0)]
	private class OptionContainerEventHandler : IDisposable
	{
		private readonly OptionsServiceImpl _service; //Field offset: 0x10
		private readonly IOptionContainer _container; //Field offset: 0x18

		public OptionContainerEventHandler(OptionsServiceImpl service, IOptionContainer container) { }

		private void ContainerOnOptionAdded(OptionDefinition obj) { }

		private void ContainerOnOptionRemoved(OptionDefinition obj) { }

		public override void Dispose() { }

	}

	[Nullable(0)]
	private class ReflectionOptionContainer : IOptionContainer
	{
		private List<OptionDefinition> _options; //Field offset: 0x10
		private readonly object _target; //Field offset: 0x18

		public override event Action<OptionDefinition> OptionAdded
		{
			 add { } //Length: 4
			 remove { } //Length: 4
		}

		public override event Action<OptionDefinition> OptionRemoved
		{
			 add { } //Length: 4
			 remove { } //Length: 4
		}

		public override bool IsDynamic
		{
			 get { } //Length: 8
		}

		private List<OptionDefinition> Options
		{
			private get { } //Length: 64
		}

		public ReflectionOptionContainer(object target) { }

		public override void add_OptionAdded(Action<OptionDefinition> value) { }

		public override void add_OptionRemoved(Action<OptionDefinition> value) { }

		protected bool Equals(ReflectionOptionContainer other) { }

		public virtual bool Equals(object obj) { }

		public override bool get_IsDynamic() { }

		private List<OptionDefinition> get_Options() { }

		public virtual int GetHashCode() { }

		public override IEnumerable<OptionDefinition> GetOptions() { }

		public override void remove_OptionAdded(Action<OptionDefinition> value) { }

		public override void remove_OptionRemoved(Action<OptionDefinition> value) { }

	}

	[CompilerGenerated]
	private EventHandler OptionsUpdated; //Field offset: 0x10
	private readonly Dictionary<IOptionContainer, List`1<OptionDefinition>> _optionContainerLookup; //Field offset: 0x18
	private readonly Dictionary<IOptionContainer, OptionContainerEventHandler> _optionContainerEventHandlerLookup; //Field offset: 0x20
	private readonly List<OptionDefinition> _options; //Field offset: 0x28
	private readonly IList<OptionDefinition> _optionsReadonly; //Field offset: 0x30

	public override event EventHandler OptionsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public override ICollection<OptionDefinition> Options
	{
		 get { } //Length: 8
	}

	public OptionsServiceImpl() { }

	[CompilerGenerated]
	public override void add_OptionsUpdated(EventHandler value) { }

	public override void AddContainer(object obj) { }

	public override void AddContainer(IOptionContainer optionContainer) { }

	public override ICollection<OptionDefinition> get_Options() { }

	private void OnOptionsUpdated() { }

	private void OptionsContainerOnOptionAdded(IOptionContainer container, OptionDefinition optionDefinition) { }

	private void OptionsContainerOnOptionRemoved(IOptionContainer container, OptionDefinition optionDefinition) { }

	[CompilerGenerated]
	public override void remove_OptionsUpdated(EventHandler value) { }

	public override void RemoveContainer(object obj) { }

	public override void RemoveContainer(IOptionContainer optionContainer) { }

	public override void Scan(object obj) { }

}

