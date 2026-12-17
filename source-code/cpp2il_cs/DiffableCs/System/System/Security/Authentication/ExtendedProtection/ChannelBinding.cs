namespace System.Security.Authentication.ExtendedProtection;

public abstract class ChannelBinding : SafeHandleZeroOrMinusOneIsInvalid
{

	public abstract int Size
	{
		 get { } //Length: 0
	}

	public abstract int get_Size() { }

}

