using System;
using UnityEngine;

public class ForecastClient : ForecastedCar
{
	private RcFastPath _leftBorder;

	private RcFastPath _rightBorder;

	public PathPosition LeftBorderPosition;

	public PathPosition RightBorderPosition;

	public RcVehicle Vehicle;

	public float FrustrumStartWidth;

	public float FrustrumEndWidth;

	private bool _observerEnabled = true;

	private ForecastResult _forecastAttractive = new ForecastResult();

	private ForecastResult _forecastRepulsive = new ForecastResult();

	private Vector2 _pos = Vector2.zero;

	private Vector2 _forecastSegment = Vector2.zero;

	public bool ObserverEnabled
	{
		get
		{
			return _observerEnabled;
		}
		set
		{
			_observerEnabled = value;
			if (_observerEnabled)
			{
				ResetBorderPositions();
			}
		}
	}

	public ForecastResult ForecastAttractive => _forecastAttractive;

	public ForecastResult ForecastRepulsive => _forecastRepulsive;

	public RcFastPath LeftBorder
	{
		get
		{
			return _leftBorder;
		}
		set
		{
			_leftBorder = value;
		}
	}

	public RcFastPath RightBorder
	{
		get
		{
			return _rightBorder;
		}
		set
		{
			_rightBorder = value;
		}
	}

	public Vector2 Pos
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _pos;
		}
	}

	public Vector2 ForecastSegment
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _forecastSegment;
		}
	}

	public float SpeedMs => ((RcVehicle)(object)_entity).GetRealSpeedMs();

	public ForecastClient(RcVehicle pVehicle)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Vehicle = pVehicle;
	}

	public void Start()
	{
		RcVehicle vehicle = Vehicle;
		vehicle.OnTeleported = (Action)Delegate.Combine(vehicle.OnTeleported, new Action(NeedResetBorderPositions));
		RcVehicle vehicle2 = Vehicle;
		vehicle2.OnAutoPilotChanged = (Action)Delegate.Combine(vehicle2.OnAutoPilotChanged, new Action(NeedResetBorderPositions));
	}

	~ForecastClient()
	{
		try
		{
			RcVehicle vehicle = Vehicle;
			vehicle.OnTeleported = (Action)Delegate.Remove(vehicle.OnTeleported, new Action(NeedResetBorderPositions));
			RcVehicle vehicle2 = Vehicle;
			vehicle2.OnAutoPilotChanged = (Action)Delegate.Remove(vehicle2.OnAutoPilotChanged, new Action(NeedResetBorderPositions));
		}
		finally
		{
			((object)this).Finalize();
		}
	}

	public override void Refresh(float pForecastTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		base.Refresh(pForecastTime);
		_pos.x = ((Component)_entity).transform.position.x;
		_pos.y = ((Component)_entity).transform.position.z;
		_forecastSegment.x = _forecastPosition.x - _pos.x;
		_forecastSegment.y = _forecastPosition.z - _pos.y;
		_forecastAttractive.Refresh();
		_forecastRepulsive.Refresh();
	}

	public bool IsObjectInFront(Forecasted pOther)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Dot(((Component)_entity).transform.rotation * Vector3.forward, pOther.CurrentPosition - CurrentPosition) >= 0f;
	}

	public bool IsObjectOnRight(Forecasted pOther)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		return RcUtils.IsOnRight(CurrentPosition, CurrentPosition + ((Component)_entity).transform.rotation * Vector3.forward, pOther.ForecastPosition, ((Component)_entity).transform.rotation * Vector3.up);
	}

	public bool IsSegmentOnRight(Vector2 pP1, Vector2 pP2)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)_entity).transform.rotation * Vector3.forward;
		Vector2 val2 = new Vector2(val.x, val.z);
		bool flag = RcUtils.IsOnRight(Pos, Pos + val2, pP1);
		bool flag2 = RcUtils.IsOnRight(Pos, Pos + val2, pP2);
		if (flag & flag2)
		{
			return true;
		}
		if (!flag && !flag2)
		{
			return false;
		}
		float num = Vector2.Dot(pP2 - pP1, val2);
		Vector2 rpOut = Vector2.zero;
		Vector2 rpOut2 = Vector2.zero;
		bool flag3 = RcUtils.SegmentsIntersection(Pos, Pos + val2 * 10000f, pP1, pP2, ref rpOut, ref rpOut2) == 0;
		if (flag)
		{
			if (num > 0f)
			{
				if (!flag3)
				{
					return true;
				}
				return false;
			}
			if (!flag3)
			{
				return false;
			}
			return true;
		}
		if (num < 0f)
		{
			if (!flag3)
			{
				return true;
			}
			return false;
		}
		if (!flag3)
		{
			return false;
		}
		return true;
	}

	public void ResetBorderPositions()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_leftBorder != null)
		{
			_leftBorder.ResetSidedPosition(ref LeftBorderPosition, ((Component)_entity).transform.position, _loopSearch: true, RcFastPath.PathSide.SIDE_RIGHT, ((Component)_entity).transform.rotation * Vector3.up);
		}
		if (_rightBorder != null)
		{
			_rightBorder.ResetSidedPosition(ref RightBorderPosition, ((Component)_entity).transform.position, _loopSearch: true, RcFastPath.PathSide.SIDE_RIGHT, ((Component)_entity).transform.rotation * Vector3.up);
		}
	}

	public void NeedResetBorderPositions()
	{
		ResetBorderPositions();
	}
}
