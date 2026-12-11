using UnityEngine;

namespace Timber_and_Stone.Utility
{

public struct STVector
{
	public readonly Vector2 TL;

	public readonly Vector2 TR;

	public readonly Vector2 BL;

	public readonly Vector2 BR;

	public STVector(float x, float y, float width, float height)
	{
		BL = new Vector2(x, y);
		TL = new Vector2(x, y + height);
		BR = new Vector2(x + width, y);
		TR = new Vector2(x + width, y + height);
	}

	public STVector(Rectangle r)
	{
		BL = new Vector2(r.xMin, r.yMin);
		TL = new Vector2(r.xMin, r.yMax);
		BR = new Vector2(r.xMax, r.yMin);
		TR = new Vector2(r.xMax, r.yMax);
	}

	private STVector(Vector2 TL, Vector2 TR, Vector2 BR, Vector2 BL)
	{
		this.TL = TL;
		this.TR = TR;
		this.BL = BL;
		this.BR = BR;
	}

	public STVector MirrorXY()
	{
		return new STVector(TL, BL, BR, TR);
	}

	public STVector MirrorX()
	{
		return new STVector(TR, TL, BL, BR);
	}

	public STVector MirrorY()
	{
		return new STVector(BL, BR, TR, TL);
	}

	public STVector RotateL90()
	{
		return new STVector(TR, BR, BL, TL);
	}

	public STVector RotateR90()
	{
		return new STVector(BL, TL, TR, BR);
	}

	public STVector Rotate180()
	{
		return new STVector(BR, BL, TL, TR);
	}
}
}
