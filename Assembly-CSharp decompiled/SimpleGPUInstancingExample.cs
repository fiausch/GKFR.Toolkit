using UnityEngine;

public class SimpleGPUInstancingExample : MonoBehaviour
{
	public Transform Prefab;

	public Material InstancedMaterial;

	private void Awake()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		InstancedMaterial.enableInstancing = true;
		int num = 5;
		for (int i = 0; i < 1000; i++)
		{
			Transform val = Object.Instantiate<Transform>(Prefab, new Vector3((float)Random.Range(-num, num), (float)(num + Random.Range(-num, num)), (float)Random.Range(-num, num)), Quaternion.identity);
			MaterialPropertyBlock val2 = new MaterialPropertyBlock();
			Color val3 = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
			val2.SetColor("_Color", val3);
			((Renderer)((Component)val).GetComponent<MeshRenderer>()).SetPropertyBlock(val2);
		}
	}
}
