using UnityEngine;

public class RcSkidMarks : MonoBehaviour
{
	private RcWheel m_pPhysicWheel;

	private GameObject m_graphicalWheel;

	private RcVehicle m_pVehicle;

	private float m_fBrakingTimer;

	private float m_fAlpha;

	private float m_fPrevAlpha;

	public int m_iPoolSize;

	public float m_fWidth;

	public float m_fLength;

	public Vector3 m_vOffset;

	public float m_fUVOffset;

	public float m_fDetailFactor;

	private int m_iNbQuads;

	private int m_iNextQuad;

	private bool m_vValidPrevPos;

	private Vector3 m_vPrevPos;

	private Vector3 m_vPrevSide;

	private bool updated;

	private Vector3[] vertices;

	private Vector3[] normals;

	private Vector4[] tangents;

	private Color[] colors;

	private Vector2[] uvs;

	private int[] triangles;

	private MeshFilter meshFilter;

	private MeshRenderer meshRenderer;

	private Mesh m_pMesh;

	public void SetPhysicWheel(RcWheel wheel)
	{
		m_pPhysicWheel = wheel;
	}

	public void SetGraphicalWheel(GameObject wheel)
	{
		m_graphicalWheel = wheel;
	}

	public RcSkidMarks()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		m_pVehicle = null;
		m_pPhysicWheel = null;
		m_fBrakingTimer = 0f;
		m_fAlpha = 0f;
		m_iPoolSize = 50;
		m_fWidth = 0.05f;
		m_fLength = 0.4f;
		m_vOffset = new Vector3(0f, 0.05f, 0f);
		m_fDetailFactor = 1f;
		m_vValidPrevPos = false;
		m_vPrevPos = Vector3.zero;
		m_vPrevSide = Vector3.zero;
		m_iNbQuads = 0;
		m_iNextQuad = 0;
		updated = false;
		m_fUVOffset = 0f;
	}

	public void Awake()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		m_pVehicle = ((Component)((Component)((Component)this).transform.parent).transform.parent).GetComponentInChildren<RcVehicle>();
		MeshFilter val = ((Component)this).GetComponent<MeshFilter>();
		if ((Object)(object)val == (Object)null)
		{
			val = (MeshFilter)((Component)this).gameObject.AddComponent(typeof(MeshFilter));
		}
		if ((Object)(object)val.mesh == (Object)null)
		{
			val.mesh = new Mesh();
		}
		m_pMesh = val.mesh;
	}

	public void Start()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		m_iNbQuads = m_iPoolSize;
		m_pMesh.Clear();
		m_pMesh.MarkDynamic();
		vertices = new Vector3[m_iPoolSize * 4];
		normals = new Vector3[m_iPoolSize * 4];
		tangents = new Vector4[m_iPoolSize * 4];
		colors = new Color[m_iPoolSize * 4];
		uvs = new Vector2[m_iPoolSize * 4];
		triangles = new int[m_iPoolSize * 6];
		for (int i = 0; i < m_iPoolSize; i++)
		{
			vertices[i * 4] = Vector3.zero;
			vertices[i * 4 + 1] = Vector3.zero;
			vertices[i * 4 + 2] = Vector3.zero;
			vertices[i * 4 + 3] = Vector3.zero;
			normals[i * 4] = Vector3.up;
			normals[i * 4 + 1] = Vector3.up;
			normals[i * 4 + 2] = Vector3.up;
			normals[i * 4 + 3] = Vector3.up;
			tangents[i * 4] = Vector4.zero;
			tangents[i * 4 + 1] = Vector4.zero;
			tangents[i * 4 + 2] = Vector4.zero;
			tangents[i * 4 + 3] = Vector4.zero;
			colors[i * 4] = new Color(0f, 0f, 0f, 0f);
			colors[i * 4 + 1] = new Color(0f, 0f, 0f, 0f);
			colors[i * 4 + 2] = new Color(0f, 0f, 0f, 0f);
			colors[i * 4 + 3] = new Color(0f, 0f, 0f, 0f);
			uvs[i * 4] = new Vector2(0f, 0f);
			uvs[i * 4 + 1] = new Vector2(1f, 0f);
			uvs[i * 4 + 2] = new Vector2(0f, 1f);
			uvs[i * 4 + 3] = new Vector2(1f, 1f);
			triangles[i * 6] = i * 4;
			triangles[i * 6 + 1] = i * 4 + 1;
			triangles[i * 6 + 2] = i * 4 + 2;
			triangles[i * 6 + 3] = i * 4;
			triangles[i * 6 + 4] = i * 4 + 2;
			triangles[i * 6 + 5] = i * 4 + 3;
		}
		m_pMesh.vertices = vertices;
		m_pMesh.normals = normals;
		m_pMesh.tangents = tangents;
		m_pMesh.colors = colors;
		m_pMesh.uv = uvs;
		m_pMesh.triangles = triangles;
	}

	public void LateUpdate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = Vector3.zero;
		((Component)this).transform.rotation = Quaternion.identity;
		if (((Component)this).transform.lossyScale != Vector3.one)
		{
			Vector3 one = Vector3.one;
			one.x = 1f / ((Component)this).transform.lossyScale.x;
			one.y = 1f / ((Component)this).transform.lossyScale.y;
			one.z = 1f / ((Component)this).transform.lossyScale.z;
			((Component)this).transform.localScale = one;
		}
		float deltaTime = Time.deltaTime;
		float driftRatio = m_pVehicle.GetDriftRatio();
		if (Mathf.Abs(driftRatio) > 0f && m_pPhysicWheel.isGrounded())
		{
			m_fAlpha = Mathf.Abs(driftRatio);
		}
		else
		{
			m_fAlpha = 0f;
		}
		float motorSpeedMS = m_pVehicle.GetMotorSpeedMS();
		if (m_pVehicle.GetMoveFactor() < 0f && motorSpeedMS > 0f)
		{
			m_fBrakingTimer += deltaTime;
		}
		else
		{
			m_fBrakingTimer = 0f;
		}
		if (m_fBrakingTimer > 0.3f)
		{
			float num = m_fBrakingTimer / 1.5f;
			m_fAlpha = Mathf.Max(Mathf.Clamp(num, 0f, 1f), m_fAlpha);
		}
		if (m_pPhysicWheel.HandBrake * 0.5f > m_fAlpha)
		{
			m_fAlpha = 0.5f * m_pPhysicWheel.HandBrake;
		}
		Vector3 forward = ((Component)m_pVehicle.GetVehiclePhysic()).transform.forward;
		Vector3 groundNormal = m_pPhysicWheel.GroundNormal;
		Vector3 val = Vector3.Cross(groundNormal, forward);
		forward = Vector3.Cross(val, groundNormal);
		Vector3 val2 = m_graphicalWheel.transform.position + groundNormal * (m_vOffset.y - m_pPhysicWheel.GetRadius()) + forward * m_vOffset.z;
		if (!m_pPhysicWheel.isGrounded() || m_fAlpha <= 0f)
		{
			m_vValidPrevPos = false;
		}
		else
		{
			if (m_pPhysicWheel.IsOnLeft())
			{
				val2 -= val * m_vOffset.x;
			}
			else if (m_pPhysicWheel.IsOnRight())
			{
				val2 += val * m_vOffset.x;
			}
			if (!m_vValidPrevPos)
			{
				m_vPrevSide = val;
				m_vPrevPos = val2;
			}
			Vector3 val3 = m_vPrevPos - val2;
			float magnitude = val3.magnitude;
			UpdateQuad(reverse: Vector3.Dot(val2 - m_vPrevPos, forward) < 0f, up: groundNormal, previousPos: m_vPrevPos, pos: val2, previousSide: m_vPrevSide, side: val, width: m_fWidth, alpha: m_fAlpha);
			updated = true;
			if (magnitude > m_fLength / m_fDetailFactor)
			{
				NextQuad();
				m_vPrevPos = val2;
				m_vPrevSide = val;
			}
			m_vValidPrevPos = true;
		}
		if (updated)
		{
			m_pMesh.Clear();
			m_pMesh.vertices = vertices;
			m_pMesh.normals = normals;
			m_pMesh.tangents = tangents;
			m_pMesh.triangles = triangles;
			m_pMesh.colors = colors;
			m_pMesh.uv = uvs;
			updated = false;
		}
	}

	public void UpdateQuad(Vector3 up, Vector3 previousPos, Vector3 pos, Vector3 previousSide, Vector3 side, float width, float alpha, bool reverse)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.Cross(pos - previousPos, up);
		val.Normalize();
		normals[m_iNextQuad * 4] = up;
		normals[m_iNextQuad * 4 + 1] = up;
		normals[m_iNextQuad * 4 + 2] = up;
		normals[m_iNextQuad * 4 + 3] = up;
		tangents[m_iNextQuad * 4] = new Vector4(val.x, val.y, val.z, 1f);
		tangents[m_iNextQuad * 4 + 1] = new Vector4(val.x, val.y, val.z, 1f);
		tangents[m_iNextQuad * 4 + 2] = new Vector4(val.x, val.y, val.z, 1f);
		tangents[m_iNextQuad * 4 + 3] = new Vector4(val.x, val.y, val.z, 1f);
		Vector3 val2 = pos - previousPos;
		float num = val2.magnitude / width;
		if (reverse)
		{
			vertices[m_iNextQuad * 4 + 3] = pos - side * width;
			uvs[m_iNextQuad * 4 + 3] = new Vector2(0f, num + m_fUVOffset);
			vertices[m_iNextQuad * 4 + 2] = pos + side * width;
			uvs[m_iNextQuad * 4 + 2] = new Vector2(1f, num + m_fUVOffset);
			vertices[m_iNextQuad * 4 + 1] = previousPos + previousSide * width;
			uvs[m_iNextQuad * 4 + 1] = new Vector2(1f, m_fUVOffset);
			vertices[m_iNextQuad * 4] = previousPos - previousSide * width;
			uvs[m_iNextQuad * 4] = new Vector2(0f, m_fUVOffset);
			colors[m_iNextQuad * 4 + 3] = new Color(0f, 0f, 0f, alpha);
			colors[m_iNextQuad * 4 + 2] = new Color(0f, 0f, 0f, alpha);
			colors[m_iNextQuad * 4 + 1] = new Color(0f, 0f, 0f, m_fPrevAlpha);
			colors[m_iNextQuad * 4] = new Color(0f, 0f, 0f, m_fPrevAlpha);
		}
		else
		{
			vertices[m_iNextQuad * 4] = pos - side * width;
			uvs[m_iNextQuad * 4] = new Vector2(0f, num + m_fUVOffset);
			vertices[m_iNextQuad * 4 + 1] = pos + side * width;
			uvs[m_iNextQuad * 4 + 1] = new Vector2(1f, num + m_fUVOffset);
			vertices[m_iNextQuad * 4 + 2] = previousPos + previousSide * width;
			uvs[m_iNextQuad * 4 + 2] = new Vector2(1f, m_fUVOffset);
			vertices[m_iNextQuad * 4 + 3] = previousPos - previousSide * width;
			uvs[m_iNextQuad * 4 + 3] = new Vector2(0f, m_fUVOffset);
			colors[m_iNextQuad * 4] = new Color(0f, 0f, 0f, alpha);
			colors[m_iNextQuad * 4 + 1] = new Color(0f, 0f, 0f, alpha);
			colors[m_iNextQuad * 4 + 2] = new Color(0f, 0f, 0f, m_fPrevAlpha);
			colors[m_iNextQuad * 4 + 3] = new Color(0f, 0f, 0f, m_fPrevAlpha);
		}
		m_fUVOffset += num;
		m_fUVOffset -= (int)m_fUVOffset;
		m_fPrevAlpha = alpha;
	}

	public void NextQuad()
	{
		m_iNextQuad++;
		if (m_iNextQuad >= m_iNbQuads)
		{
			m_iNextQuad = 0;
		}
	}
}
