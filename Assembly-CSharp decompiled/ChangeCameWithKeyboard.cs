using UnityEngine;

public class ChangeCameWithKeyboard : MonoBehaviour
{
	public Camera camera1;

	public Camera camera2;

	public Camera camera3;

	public Camera camera4;

	public Camera camera5;

	public Camera camera6;

	public Camera camera7;

	public Camera camera8;

	public Camera camera9;

	public Camera camera10;

	public GameObject Kart1;

	public GameObject Kart2;

	public GameObject Kart3;

	public GameObject Kart4;

	public GameObject Kart5;

	public GameObject Kart6;

	public GameObject Kart7;

	public GameObject Kart8;

	public GameObject Kart9;

	public GameObject Kart10;

	private void Start()
	{
		((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = true;
		((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
		((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
		Kart1.SetActive(true);
		Kart2.SetActive(false);
		Kart3.SetActive(false);
		Kart4.SetActive(false);
		Kart5.SetActive(false);
		Kart6.SetActive(false);
		Kart7.SetActive(false);
		Kart8.SetActive(false);
		Kart9.SetActive(false);
		Kart10.SetActive(false);
	}

	private void Update()
	{
		if (Input.GetKey((KeyCode)49))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(true);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)50))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(true);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)51))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(true);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)52))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(true);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)53))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(true);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)54))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(true);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)55))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(true);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)56))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(true);
			Kart9.SetActive(false);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)57))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = true;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = false;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(true);
			Kart10.SetActive(false);
		}
		if (Input.GetKey((KeyCode)48))
		{
			((Behaviour)((Component)camera1).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera2).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera3).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera4).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera5).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera6).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera7).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera8).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera9).GetComponent<Camera>()).enabled = false;
			((Behaviour)((Component)camera10).GetComponent<Camera>()).enabled = true;
			Kart1.SetActive(false);
			Kart2.SetActive(false);
			Kart3.SetActive(false);
			Kart4.SetActive(false);
			Kart5.SetActive(false);
			Kart6.SetActive(false);
			Kart7.SetActive(false);
			Kart8.SetActive(false);
			Kart9.SetActive(false);
			Kart10.SetActive(true);
		}
	}
}
