namespace Grpc.Core;

[NullableContext(1)]
public interface IMethod
{

	public string FullName
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public string ServiceName
	{
		 get { } //Length: 0
	}

	public MethodType Type
	{
		 get { } //Length: 0
	}

	public string get_FullName() { }

	public string get_Name() { }

	public string get_ServiceName() { }

	public MethodType get_Type() { }

}

