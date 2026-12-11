using UnityEngine;

public class Forecasted : MonoBehaviour
{
	public float Range;

	public float Weight;

	protected MonoBehaviour _entity;

	protected bool _forecastEnabled = true;

	protected Vector3 _forecastPosition = Vector3.zero;

	protected Vector3 _linearVelocity = Vector3.zero;

	protected Vector3 _prevPos = Vector3.zero;

	protected bool _hit;

	public MonoBehaviour Entity
	{
		get
		{
			return _entity;
		}
		set
		{
			_entity = value;
		}
	}

	public bool ForecastEnabled
	{
		get
		{
			return _forecastEnabled;
		}
		set
		{
			_forecastEnabled = value;
		}
	}

	public Vector3 CurrentPosition
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((Component)this).transform.position;
		}
	}

	public Vector3 ForecastPosition
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _forecastPosition;
		}
	}

	public Forecasted()
		: this(null)
	{
	}

	public Forecasted(MonoBehaviour pEntity)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_entity = pEntity;
		_prevPos = ((Component)this).transform.position;
	}

	public virtual void Refresh(float pForecastTime)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (Time.deltaTime != 0f)
		{
			_linearVelocity = (CurrentPosition - _prevPos) / Time.deltaTime;
		}
		_prevPos = CurrentPosition;
		_forecastPosition = Vector3.Cross(CurrentPosition, _linearVelocity) * pForecastTime;
		_hit = false;
	}

	public virtual float GetWeightFor(ForecastClient pClient)
	{
		return Weight;
	}

	public virtual bool IsAttractiveFor(ForecastClient pClient)
	{
		return false;
	}

	public virtual bool HasInfluenceFor(ForecastClient pClient)
	{
		return false;
	}

	public void ForecastCollision(ForecastClient pAI, float pForecastTime)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		if (!HasInfluenceFor(pAI))
		{
			return;
		}
		Vector3 val = ForecastPosition - pAI.CurrentPosition;
		float sqrMagnitude = val.sqrMagnitude;
		float num = pAI.FrustrumEndWidth + pAI.SpeedMs * pForecastTime + Range;
		float num2 = 0f;
		if (sqrMagnitude < num * num)
		{
			Vector2 forecastSegment = pAI.ForecastSegment;
			if ((double)forecastSegment.magnitude < 1E-12)
			{
				return;
			}
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			forecastSegment = pAI.ForecastSegment;
			float num6 = 1f / forecastSegment.magnitude;
			num3 = ((ForecastPosition.x - pAI.Pos.x) * pAI.ForecastSegment.x + (ForecastPosition.z - pAI.Pos.y) * pAI.ForecastSegment.y) * num6;
			if (num3 < 0f)
			{
				num4 = pAI.Pos.x - ForecastPosition.x;
				num5 = pAI.Pos.y - ForecastPosition.z;
			}
			else if (num3 > 1f)
			{
				num4 = pAI.ForecastPosition.x - ForecastPosition.x;
				num5 = pAI.ForecastPosition.z - ForecastPosition.z;
			}
			else
			{
				num4 = (1f - num3) * pAI.Pos.x + num3 * pAI.ForecastPosition.x - ForecastPosition.x;
				num5 = (1f - num3) * pAI.Pos.y + num3 * pAI.ForecastPosition.z - ForecastPosition.z;
			}
			sqrMagnitude = num4 * num4 + num5 * num5;
			float num7 = pAI.FrustrumStartWidth + Mathf.Min(num3, 1f) * (pAI.FrustrumEndWidth - pAI.FrustrumStartWidth);
			num = Range + num7;
			if (sqrMagnitude < num * num)
			{
				num2 += num - RcUtils.FastSqrtApprox(sqrMagnitude);
				_hit = true;
			}
		}
		if (!(num2 > 0f))
		{
			return;
		}
		float num8 = GetWeightFor(pAI) * num2;
		bool flag = IsAttractiveFor(pAI);
		if (pAI.IsObjectOnRight(this))
		{
			if (flag)
			{
				pAI.ForecastAttractive.Direction -= num8;
				pAI.ForecastAttractive.Weight += num8;
			}
			else
			{
				pAI.ForecastRepulsive.Direction -= num8;
				pAI.ForecastRepulsive.Weight += num8;
			}
		}
		else if (flag)
		{
			pAI.ForecastAttractive.Direction += num8;
			pAI.ForecastAttractive.Weight += num8;
		}
		else
		{
			pAI.ForecastRepulsive.Direction += num8;
			pAI.ForecastRepulsive.Weight += num8;
		}
	}
}
