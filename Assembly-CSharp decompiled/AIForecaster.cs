using UnityEngine;

public class AIForecaster : MonoBehaviour
{
	public const int MAX_NB_AI_FORECAST = 8;

	public const int MAX_FORECASTED_OBJECTS = 512;

	public const int MAX_FORECASTED_POLYGONS = 32;

	public float BordersRange;

	public float BordersWeight;

	public float ForecastTime;

	public Forecasted[] ForecastedObjects = new Forecasted[512];

	public ForecastClient[] ForecastClients = new ForecastClient[8];

	protected uint _nbForecastedObjects;

	public void UnableForecast(int pVehicleId, bool pEnable)
	{
		if ((Object)(object)ForecastClients[pVehicleId] != (Object)null)
		{
			ForecastClients[pVehicleId].ForecastEnabled = pEnable;
		}
	}

	public void UnableObserver(int pVehicleId, bool pEnable)
	{
		if (Object.op_Implicit((Object)(object)ForecastClients[pVehicleId]))
		{
			ForecastClients[pVehicleId].ObserverEnabled = pEnable;
		}
	}

	public virtual void Update()
	{
		for (int i = 0; i < 8; i++)
		{
			if (Object.op_Implicit((Object)(object)ForecastClients[i]))
			{
				ForecastClients[i].Refresh(ForecastTime);
			}
		}
		for (uint num = 0u; num < _nbForecastedObjects; num++)
		{
			if (ForecastedObjects[num].ForecastEnabled)
			{
				ForecastedObjects[num].Refresh(ForecastTime);
			}
		}
		ForecastObjects();
		ForecastBorders();
		ForecastPolygons();
	}

	public ForecastResult GetRepulsiveForecast(int pVehicleId)
	{
		return ForecastClients[pVehicleId].ForecastRepulsive;
	}

	public ForecastResult GetAttractiveForecast(int pVehicleId)
	{
		return ForecastClients[pVehicleId].ForecastRepulsive;
	}

	public void Reset()
	{
		for (int i = 0; i < 8; i++)
		{
			if ((Object)(object)ForecastClients[i] != (Object)null)
			{
				ForecastClients[i].ResetBorderPositions();
			}
		}
	}

	public void RegisterClient(RcVehicle pVehicle, RcFastPath pLeftBorder, RcFastPath pRightBorder)
	{
		ForecastClient forecastClient = new ForecastClient(pVehicle);
		forecastClient.LeftBorder = pLeftBorder;
		forecastClient.RightBorder = pRightBorder;
		ForecastClients[pVehicle.GetVehicleId()] = forecastClient;
	}

	public void UnRegisterClient(RcVehicle pVehicle)
	{
		ForecastClients[pVehicle.GetVehicleId()] = null;
	}

	public virtual void RegisterEntity(MonoBehaviour pEntity, int pType)
	{
		Forecasted forecasted = null;
		switch (pType)
		{
		default:
			return;
		case 3:
			forecasted = new Forecasted(pEntity);
			break;
		case 4:
			forecasted = new Forecasted(pEntity);
			break;
		}
		ForecastedObjects[_nbForecastedObjects] = forecasted;
		_nbForecastedObjects++;
	}

	public void UnRegisterEntity(MonoBehaviour pEntity)
	{
		for (uint num = 0u; num < _nbForecastedObjects; num++)
		{
			if ((Object)(object)ForecastedObjects[num].Entity == (Object)(object)pEntity)
			{
				ForecastedObjects[num] = null;
				ForecastedObjects[num] = ForecastedObjects[_nbForecastedObjects - 1];
				ForecastedObjects[_nbForecastedObjects - 1] = null;
				_nbForecastedObjects--;
				break;
			}
		}
	}

	protected virtual void ForecastObjects()
	{
		for (int i = 0; i < 8; i++)
		{
			ForecastClient forecastClient = ForecastClients[i];
			if (!((Object)(object)forecastClient != (Object)null) || !forecastClient.ObserverEnabled)
			{
				continue;
			}
			for (uint num = 0u; num < _nbForecastedObjects; num++)
			{
				if (ForecastedObjects[num].ForecastEnabled && (Object)(object)ForecastedObjects[num].Entity != (Object)(object)ForecastClients[i].Entity && forecastClient.IsObjectInFront(ForecastedObjects[num]))
				{
					ForecastedObjects[num].ForecastCollision(forecastClient, ForecastTime);
				}
			}
		}
	}

	protected virtual void ForecastBorders()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		if (!(BordersWeight > 0f))
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			ForecastClient forecastClient = ForecastClients[i];
			if (!((Object)(object)forecastClient != (Object)null) || !forecastClient.ObserverEnabled)
			{
				continue;
			}
			Vector3 forecastPosition = forecastClient.ForecastPosition;
			Vector3 up = ((Component)forecastClient.Entity).transform.rotation * Vector3.up;
			RcFastPath leftBorder = forecastClient.LeftBorder;
			RcFastPath rightBorder = forecastClient.RightBorder;
			if (leftBorder == null || rightBorder == null)
			{
				continue;
			}
			leftBorder.UpdatePathPosition(ref forecastClient.LeftBorderPosition, forecastPosition, 5, 1, _2D: false, _loopSearch: true);
			rightBorder.UpdatePathPosition(ref forecastClient.RightBorderPosition, forecastPosition, 5, 1, _2D: false, _loopSearch: true);
			float bordersRange = BordersRange;
			float num = bordersRange * bordersRange;
			float sqrDist = forecastClient.RightBorderPosition.sqrDist;
			if (rightBorder.IsOnRight(forecastPosition, forecastClient.RightBorderPosition, up))
			{
				float num2 = bordersRange + RcUtils.FastSqrtApprox(sqrDist);
				num2 = Mathf.Min(num2, 2f * bordersRange);
				forecastClient.ForecastRepulsive.Direction -= BordersWeight * num2;
				forecastClient.ForecastRepulsive.Weight += BordersWeight * num2;
				continue;
			}
			if (sqrDist < num)
			{
				float num3 = bordersRange - RcUtils.FastSqrtApprox(sqrDist);
				forecastClient.ForecastRepulsive.Direction -= BordersWeight * num3;
				forecastClient.ForecastRepulsive.Weight += BordersWeight * num3;
				continue;
			}
			float sqrDist2 = forecastClient.LeftBorderPosition.sqrDist;
			if (!leftBorder.IsOnRight(forecastPosition, forecastClient.LeftBorderPosition, up))
			{
				float num4 = bordersRange + RcUtils.FastSqrtApprox(sqrDist2);
				num4 = Mathf.Min(num4, 2f * bordersRange);
				forecastClient.ForecastRepulsive.Direction += BordersWeight * num4;
				forecastClient.ForecastRepulsive.Weight += BordersWeight * num4;
			}
			else if (sqrDist2 < num)
			{
				float num5 = bordersRange - RcUtils.FastSqrtApprox(sqrDist2);
				forecastClient.ForecastRepulsive.Direction += BordersWeight * num5;
				forecastClient.ForecastRepulsive.Weight += BordersWeight * num5;
			}
		}
	}

	protected virtual void ForecastPolygons()
	{
		for (int i = 0; i < 8; i++)
		{
			ForecastClient forecastClient = ForecastClients[i];
			if ((Object)(object)forecastClient != (Object)null)
			{
				_ = forecastClient.ObserverEnabled;
			}
		}
	}
}
