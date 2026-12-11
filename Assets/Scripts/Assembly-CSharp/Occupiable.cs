using UnityEngine;

public class Occupiable : MonoBehaviour
{
	public ALivingEntity unit { get; set; }

	public bool isOccupied()
	{
		return unit != null && unit.usingObject == this;
	}

	public ALivingEntity getOccupant()
	{
		return (!isOccupied()) ? null : unit;
	}

	public void setOccupant(ALivingEntity unit)
	{
		if (unit == null)
		{
			if (unit != null && unit.usingObject == this)
			{
				unit.usingObject = null;
			}
		}
		else
		{
			unit.usingObject = this;
		}
		this.unit = unit;
	}
}
