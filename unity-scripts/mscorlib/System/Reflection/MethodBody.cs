using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace System.Reflection;

[ComVisible(true)]
public class MethodBody
{
	private ExceptionHandlingClause[] clauses;

	private LocalVariableInfo[] locals;

	private byte[] il;

	private bool init_locals;

	private int sig_token;

	private int max_stack;

	public virtual IList<LocalVariableInfo> LocalVariables => null;

	protected MethodBody()
	{
	}

	internal MethodBody(ExceptionHandlingClause[] clauses, LocalVariableInfo[] locals, byte[] il, bool init_locals, int sig_token, int max_stack)
	{
	}

	public virtual byte[] GetILAsByteArray()
	{
		return null;
	}
}
