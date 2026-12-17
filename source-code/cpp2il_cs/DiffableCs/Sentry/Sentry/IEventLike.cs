namespace Sentry;

[NullableContext(1)]
public interface IEventLike : IHasTags, IHasExtra
{

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs
	{
		 get { } //Length: 0
	}

	public SentryContexts Contexts
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public string Distribution
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	[Nullable(2)]
	public string Environment
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public IReadOnlyList<String> Fingerprint
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Nullable<SentryLevel> Level
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Nullable(2)]
	public string Release
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public SentryRequest Request
	{
		 get { } //Length: 0
	}

	public SdkVersion Sdk
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public string TransactionName
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public SentryUser User
	{
		 get { } //Length: 0
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb) { }

	public IReadOnlyCollection<Breadcrumb> get_Breadcrumbs() { }

	public SentryContexts get_Contexts() { }

	[NullableContext(2)]
	public string get_Distribution() { }

	[NullableContext(2)]
	public string get_Environment() { }

	public IReadOnlyList<String> get_Fingerprint() { }

	public Nullable<SentryLevel> get_Level() { }

	[NullableContext(2)]
	public string get_Release() { }

	public SentryRequest get_Request() { }

	public SdkVersion get_Sdk() { }

	[NullableContext(2)]
	public string get_TransactionName() { }

	public SentryUser get_User() { }

	[NullableContext(2)]
	public void set_Distribution(string value) { }

	[NullableContext(2)]
	public void set_Environment(string value) { }

	public void set_Fingerprint(IReadOnlyList<String> value) { }

	public void set_Level(Nullable<SentryLevel> value) { }

	[NullableContext(2)]
	public void set_Release(string value) { }

	[NullableContext(2)]
	public void set_TransactionName(string value) { }

}

