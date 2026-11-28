using System.Runtime.InteropServices;

namespace ASCOM.HUBOI;

[ComVisible(false)]
public class ReferenceCountedObjectBase
{
	public ReferenceCountedObjectBase()
	{
		Server.CountObject();
	}

	~ReferenceCountedObjectBase()
	{
		Server.UncountObject();
		Server.ExitIf();
	}
}
