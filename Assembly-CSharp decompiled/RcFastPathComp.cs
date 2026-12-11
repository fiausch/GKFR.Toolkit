using UnityEngine;

[ExecuteInEditMode]
public class RcFastPathComp : MonoBehaviour
{
	public bool m_bLoop;

	public bool m_bDebugDraw;

	public Color m_cDebugColor;

	public Transform m_pTransform;

	public RcFastPath Path { get; set; }

	public int m_SelectedIndex { get; set; }

	public int m_SelectedSide { get; set; }

	public bool IsLooping()
	{
		return m_bLoop;
	}

	public void SetLoop(bool val)
	{
		m_bLoop = val;
	}

	public RcFastPathComp()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		m_bLoop = true;
		m_bDebugDraw = false;
		m_cDebugColor = Color.green;
	}

	public void OnEnable()
	{
		for (int i = 0; i < ((Component)this).transform.childCount; i++)
		{
			Transform child = ((Component)this).transform.GetChild(i);
			if ((Object)(object)((Component)child).gameObject.GetComponent<GkPathControlPoint>() == (Object)null)
			{
				((Component)child).gameObject.AddComponent<GkPathControlPoint>();
			}
		}
	}

	public void Start()
	{
		m_SelectedIndex = -1;
		m_pTransform = ((Component)this).transform;
	}

	public Transform GetPointTransform(int i)
	{
		if (m_bLoop)
		{
			if (i < 0)
			{
				i += m_pTransform.childCount;
			}
			i %= m_pTransform.childCount;
		}
		else if (i < 0)
		{
			i = 0;
		}
		else
		{
			int num = m_pTransform.childCount - 1;
			if (i > num)
			{
				i = num;
			}
		}
		return m_pTransform.GetChild(i);
	}

	public Vector3 GetPoint(int i)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetPointTransform(i).position;
	}

	public Vector3 CalcNormalizedTangent(int i)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = GetPoint(i) - GetPoint(i - 1);
		val.Normalize();
		Vector3 val2 = GetPoint(i + 1) - GetPoint(i);
		val2.Normalize();
		Vector3 result = val + val2;
		result.Normalize();
		return result;
	}

	public bool CalcRotation(int i)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Transform child = ((Component)this).transform.GetChild(i);
		Vector3 pos = child.position;
		Vector3 pos2 = pos + Vector3.left * 0.1f;
		Vector3 pos3 = pos + Vector3.forward * 0.1f;
		Vector3 up_dir = child.rotation * Vector3.up;
		Vector3 val = CalcNormalizedTangent(i);
		if (RcUtils.DropPoint(ref pos, up_dir) && RcUtils.DropPoint(ref pos2, up_dir) && RcUtils.DropPoint(ref pos3, up_dir))
		{
			Vector3 val2 = pos - child.position;
			if (val2.sqrMagnitude < 1f)
			{
				Vector3 val3 = pos2 - pos;
				Vector3 val4 = pos3 - pos;
				Vector3 val5 = Vector3.Cross(val3, val4);
				child.rotation = Quaternion.LookRotation(val, val5);
				return true;
			}
		}
		child.rotation = Quaternion.LookRotation(val, Vector3.up);
		return false;
	}

	public AIPathHandler GetAIPathHandler()
	{
		return ((Component)this).gameObject.GetComponentInParent<AIPathHandler>();
	}

	public AIDriveSettings GetAIDriveSettings()
	{
		AIPathHandler aIPathHandler = GetAIPathHandler();
		if ((Object)(object)aIPathHandler == (Object)null)
		{
			return null;
		}
		return aIPathHandler.m_AiSettings;
	}

	public void SetLeftWidth(int id, float dist)
	{
		((Component)((Component)this).transform.GetChild(id)).gameObject.GetComponent<GkPathControlPoint>().m_LeftWidth = dist;
		if (Path != null)
		{
			Path.SetLeftWidth(id, dist);
		}
	}

	public void SetRightWidth(int id, float dist)
	{
		((Component)((Component)this).transform.GetChild(id)).gameObject.GetComponent<GkPathControlPoint>().m_RightWidth = dist;
		if (Path != null)
		{
			Path.SetRightWidth(id, dist);
		}
	}

	private float FindBorder(Vector3 start_pos, Vector3 binormal, Vector3 up_dir, LayerMask drivable_layer_mask, out bool is_wall)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = binormal * 0.2f;
		Vector3 val2 = start_pos;
		Vector3 val3 = val2;
		int num = 0;
		float num2 = 2f;
		float num3 = 2f;
		RaycastHit val4 = default;
		for (int i = 0; i < 250; i++)
		{
			if (!Physics.Raycast(val2 + num3 * up_dir, -up_dir, ref val4, 100f))
			{
				break;
			}
			if (((1 << ((Component)val4.collider).gameObject.layer) & LayerMask.op_Implicit(drivable_layer_mask)) == 0)
			{
				break;
			}
			if (i > 0)
			{
				if (Mathf.Abs(num2 - val4.distance) > 0.2f)
				{
					break;
				}
				binormal = val4.point - val3;
				binormal.Normalize();
				Vector3 val5 = Vector3.Cross(up_dir, binormal);
				val5.Normalize();
				up_dir = Vector3.Cross(binormal, val5);
			}
			val3 = val4.point;
			num2 = val4.distance;
			if (Physics.Raycast(val2, binormal, ref val4, 100f) && ((1 << ((Component)val4.collider).gameObject.layer) & LayerMask.op_Implicit(drivable_layer_mask)) == 0 && val4.distance <= 0.2f)
			{
				is_wall = true;
				return (float)num * 0.2f;
			}
			val = binormal * 0.2f;
			val2 += val;
			num = i;
		}
		is_wall = false;
		return (float)num * 0.2f;
	}

	public void RemoveBordersSpikes()
	{
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < Path.m_iNbPoints; i++)
		{
			GkPathControlPoint component = ((Component)((Component)this).transform.GetChild(i)).gameObject.GetComponent<GkPathControlPoint>();
			float num3 = Mathf.Abs(component.m_LeftWidth);
			float num4 = Mathf.Abs(component.m_RightWidth);
			if (i > 1)
			{
				float num5 = num3 - num;
				if (num5 > num * 2f)
				{
					flag = true;
				}
				else if (flag && num5 < 0f - num3 * 2f)
				{
					SetLeftWidth(i - 1, num3);
				}
				num5 = num4 - num2;
				if (num5 > num2 * 2f)
				{
					flag2 = true;
				}
				else if (flag2 && num5 < 0f - num4 * 2f)
				{
					SetRightWidth(i - 1, num4);
				}
			}
			num = num3;
			num2 = num4;
		}
	}

	public void DetectBorders()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (Path == null)
		{
			return;
		}
		AIDriveSettings aIDriveSettings = GetAIDriveSettings();
		if (aIDriveSettings == null)
		{
			return;
		}
		float dist = 0f;
		float dist2 = 0f;
		for (int i = 0; i < Path.m_iNbPoints; i++)
		{
			Transform child = ((Component)this).transform.GetChild(i);
			GkPathControlPoint component = ((Component)child).gameObject.GetComponent<GkPathControlPoint>();
			Vector3 up_dir = ((Component)component).transform.rotation * Vector3.up;
			float num = FindBorder(child.position, -Path.GetBiNormal(i), up_dir, aIDriveSettings.m_DrivableLayers, out var is_wall);
			if (num < -0.1f || num > 0.1f)
			{
				SetLeftWidth(i, num);
			}
			else if (i > 0)
			{
				SetLeftWidth(i, dist);
			}
			component.LeftSideIsWall = is_wall;
			num = FindBorder(child.position, Path.GetBiNormal(i), up_dir, aIDriveSettings.m_DrivableLayers, out is_wall);
			if (num < -0.1f || num > 0.1f)
			{
				SetRightWidth(i, num);
			}
			else if (i > 0)
			{
				SetRightWidth(i, dist2);
			}
			component.RightSideIsWall = is_wall;
			dist = component.m_LeftWidth;
			dist2 = component.m_RightWidth;
		}
		RemoveBordersSpikes();
	}

	public void UpdateInternalData()
	{
		if (Path != null)
		{
			Path.UpdateInternalData(((Component)m_pTransform).gameObject);
			if (((Component)((Component)this).transform.GetChild(0)).gameObject.GetComponent<GkPathControlPoint>().m_LeftWidth == 100f)
			{
				DetectBorders();
			}
		}
	}
}
