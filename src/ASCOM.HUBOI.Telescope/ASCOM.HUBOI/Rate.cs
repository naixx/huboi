using System;
using System.Runtime.InteropServices;
using ASCOM.DeviceInterface;

namespace ASCOM.HUBOI;

[Guid("a8716efe-55da-4704-a622-878cc7b93fe0")]
[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
public class Rate : IRate
{
	private double maximum = 0.0;

	private double minimum = 0.0;

	public double Maximum
	{
		get
		{
			return maximum;
		}
		set
		{
			maximum = value;
		}
	}

	public double Minimum
	{
		get
		{
			return minimum;
		}
		set
		{
			minimum = value;
		}
	}

	internal Rate(double minimum, double maximum)
	{
		this.maximum = maximum;
		this.minimum = minimum;
	}

	public void Dispose()
	{
		throw new System.NotImplementedException();
	}
}
