using System;
using System.Collections;
using System.Runtime.InteropServices;
using ASCOM.DeviceInterface;

namespace ASCOM.HUBOI;

[Guid("41942719-e9a2-44b7-988e-cebf95119298")]
[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
public class AxisRates : IAxisRates, IEnumerable
{
	private TelescopeAxes axis;

	private readonly Rate[] rates;

	public int Count => rates.Length;

	public IRate this[int index] => rates[index - 1];

	internal AxisRates(TelescopeAxes axis)
	{
		this.axis = axis;
		switch (axis)
		{
		case TelescopeAxes.axisPrimary:
		case TelescopeAxes.axisSecondary:
			SharedResources.dbSlewSpeed1Deg = (double)SharedResources.nSlewSpeed1 * 15.0 / 3600.0;
			SharedResources.dbSlewSpeed2Deg = (double)SharedResources.nSlewSpeed2 * 15.0 / 3600.0;
			SharedResources.dbSlewSpeed3Deg = (double)SharedResources.nSlewSpeed3 * 15.0 / 3600.0;
			rates = new Rate[3]
			{
				new Rate(SharedResources.dbSlewSpeed1Deg, SharedResources.dbSlewSpeed1Deg),
				new Rate(SharedResources.dbSlewSpeed2Deg, SharedResources.dbSlewSpeed2Deg),
				new Rate(SharedResources.dbSlewSpeed3Deg, SharedResources.dbSlewSpeed3Deg)
			};
			break;
		case TelescopeAxes.axisTertiary:
			rates = new Rate[0];
			break;
		}
	}

	public void Dispose()
	{
		throw new System.NotImplementedException();
	}

	public IEnumerator GetEnumerator()
	{
		return rates.GetEnumerator();
	}
}
