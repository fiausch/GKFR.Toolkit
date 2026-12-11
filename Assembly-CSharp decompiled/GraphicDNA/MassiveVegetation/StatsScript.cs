using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GraphicDNA.MassiveVegetation;

public class StatsScript : MonoBehaviour
{
	public Text TextObj;

	private int totalBillboardCount;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		totalBillboardCount = 0;
		Scene activeScene = SceneManager.GetActiveScene();
		GameObject[] rootGameObjects = activeScene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			BillBoards[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<BillBoards>();
			foreach (BillBoards billBoards in componentsInChildren)
			{
				totalBillboardCount += billBoards.Units.Count;
			}
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = 1f / Time.deltaTime;
		TextObj.text = " Billboard Count: " + totalBillboardCount + "\n dt: " + deltaTime.ToString("f3") + "ms - FPS: " + num.ToString("f1");
	}
}
