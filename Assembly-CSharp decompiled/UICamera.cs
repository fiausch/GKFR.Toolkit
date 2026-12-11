using System;
using System.Collections.Generic;
using Rewired;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Camera")]
[RequireComponent(typeof(Camera))]
public class UICamera : MonoBehaviour
{
	public enum ClickNotification
	{
		None,
		Always,
		BasedOnDelta
	}

	public class MouseOrTouch
	{
		public Vector2 pos;

		public Vector2 delta;

		public Vector2 totalDelta;

		public Camera pressedCam;

		public GameObject current;

		public GameObject pressed;

		public GameObject dragged;

		public float clickTime;

		public ClickNotification clickNotification = ClickNotification.Always;

		public bool touchBegan = true;

		public bool pressStarted;

		public bool dragStarted;
	}

	private class Highlighted
	{
		public GameObject go;

		public int counter;
	}

	public delegate void OnCustomInput();

	public bool debug;

	public bool useMouse = true;

	public bool useTouch = true;

	public bool allowMultiTouch = true;

	public bool stickyPress = true;

	public LayerMask eventReceiverMask = LayerMask.op_Implicit(-1);

	public bool clipRaycasts = true;

	public float tooltipDelay = 1f;

	public bool stickyTooltip = true;

	public float mouseDragThreshold = 4f;

	public float mouseClickThreshold = 10f;

	public float touchDragThreshold = 40f;

	public float touchClickThreshold = 40f;

	public float rangeDistance = -1f;

	public string scrollAxisName = "Mouse ScrollWheel";

	public string rewiredVerticalActionName = "Vertical";

	public string rewiredVertical2ActionName = "Vertical2";

	public string rewiredHorizontalActionName = "Horizontal";

	public string rewiredHorizontal2ActionName = "Horizontal2";

	public string rewiredSubmitActionName = "Submit";

	public string rewiredCancelActionName = "Cancel";

	public int inputPlayerIdx;

	public static OnCustomInput onCustomInput;

	public static bool showTooltips = true;

	public static Vector2 lastTouchPosition = Vector2.zero;

	public static RaycastHit lastHit;

	public static UICamera current = null;

	public static Camera currentCamera = null;

	public static int currentTouchID = -1;

	public static MouseOrTouch currentTouch = null;

	public bool inputHasFocus;

	public static GameObject genericEventHandler;

	public static GameObject fallThrough;

	private static List<UICamera> mList = new List<UICamera>();

	private static List<Highlighted> mHighlighted = new List<Highlighted>();

	private static GameObject mSel = null;

	private static MouseOrTouch[] mMouse = new MouseOrTouch[3]
	{
		new MouseOrTouch(),
		new MouseOrTouch(),
		new MouseOrTouch()
	};

	private static GameObject mHover;

	private static MouseOrTouch mController = new MouseOrTouch();

	private static Dictionary<int, MouseOrTouch> mTouches = new Dictionary<int, MouseOrTouch>();

	private GameObject mTooltip;

	private Camera mCam;

	private LayerMask mLayerMask;

	private float mTooltipTime;

	private bool mIsEditor;

	public static bool isDragging = false;

	public static GameObject hoveredObject;

	private static RaycastHit mEmpty = default;

	private bool handlesEvents => (Object)(object)eventHandler == (Object)(object)this;

	public Camera cachedCamera
	{
		get
		{
			if ((Object)(object)mCam == (Object)null)
			{
				mCam = ((Component)this).GetComponent<Camera>();
			}
			return mCam;
		}
	}

	public static GameObject selectedObject
	{
		get
		{
			return mSel;
		}
		set
		{
			if (!((Object)(object)mSel != (Object)(object)value))
			{
				return;
			}
			if ((Object)(object)mSel != (Object)null)
			{
				UICamera uICamera = FindCameraForLayer(mSel.layer);
				if ((Object)(object)uICamera != (Object)null)
				{
					current = uICamera;
					currentCamera = uICamera.mCam;
					Notify(mSel, "OnSelect", false);
					Highlight(mSel, highlighted: false);
					current = null;
				}
			}
			mSel = value;
			if ((Object)(object)mSel != (Object)null)
			{
				UICamera uICamera2 = FindCameraForLayer(mSel.layer);
				if ((Object)(object)uICamera2 != (Object)null)
				{
					current = uICamera2;
					currentCamera = uICamera2.mCam;
					Highlight(mSel, highlighted: true);
					Notify(mSel, "OnSelect", true);
					current = null;
				}
			}
		}
	}

	public static int touchCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, MouseOrTouch> mTouch in mTouches)
			{
				if ((Object)(object)mTouch.Value.pressed != (Object)null)
				{
					num++;
				}
			}
			for (int i = 0; i < mMouse.Length; i++)
			{
				if ((Object)(object)mMouse[i].pressed != (Object)null)
				{
					num++;
				}
			}
			if ((Object)(object)mController.pressed != (Object)null)
			{
				num++;
			}
			return num;
		}
	}

	public static int dragCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<int, MouseOrTouch> mTouch in mTouches)
			{
				if ((Object)(object)mTouch.Value.dragged != (Object)null)
				{
					num++;
				}
			}
			for (int i = 0; i < mMouse.Length; i++)
			{
				if ((Object)(object)mMouse[i].dragged != (Object)null)
				{
					num++;
				}
			}
			if ((Object)(object)mController.dragged != (Object)null)
			{
				num++;
			}
			return num;
		}
	}

	public static Camera mainCamera
	{
		get
		{
			UICamera uICamera = eventHandler;
			if (!((Object)(object)uICamera != (Object)null))
			{
				return null;
			}
			return uICamera.cachedCamera;
		}
	}

	public static UICamera eventHandler
	{
		get
		{
			for (int i = 0; i < mList.Count; i++)
			{
				UICamera uICamera = mList[i];
				if (!((Object)(object)uICamera == (Object)null) && ((Behaviour)uICamera).enabled && NGUITools.GetActive(((Component)uICamera).gameObject))
				{
					return uICamera;
				}
			}
			return null;
		}
	}

	private void OnApplicationQuit()
	{
		mHighlighted.Clear();
	}

	private static int CompareFunc(UICamera a, UICamera b)
	{
		if (a.cachedCamera.depth < b.cachedCamera.depth)
		{
			return 1;
		}
		if (a.cachedCamera.depth > b.cachedCamera.depth)
		{
			return -1;
		}
		return 0;
	}

	public static bool Raycast(Vector3 inPos, out RaycastHit hit)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < mList.Count; i++)
		{
			UICamera uICamera = mList[i];
			if (!((Behaviour)uICamera).enabled || !NGUITools.GetActive(((Component)uICamera).gameObject))
			{
				continue;
			}
			currentCamera = uICamera.cachedCamera;
			Vector3 val = currentCamera.ScreenToViewportPoint(inPos);
			if (float.IsNaN(val.x) || float.IsNaN(val.y) || val.x < 0f || val.x > 1f || val.y < 0f || val.y > 1f)
			{
				continue;
			}
			Ray val2 = currentCamera.ScreenPointToRay(inPos);
			int num = currentCamera.cullingMask & LayerMask.op_Implicit(uICamera.eventReceiverMask);
			float num2 = ((uICamera.rangeDistance > 0f) ? uICamera.rangeDistance : (currentCamera.farClipPlane - currentCamera.nearClipPlane));
			if (uICamera.clipRaycasts)
			{
				RaycastHit[] array = Physics.RaycastAll(val2, num2, num);
				if (array.Length > 1)
				{
					Array.Sort(array, (RaycastHit r1, RaycastHit r2) => r1.distance.CompareTo(r2.distance));
					int num3 = 0;
					for (int num4 = array.Length; num3 < num4; num3++)
					{
						if (IsVisible(ref array[num3]))
						{
							hit = array[num3];
							return true;
						}
					}
				}
				else if (array.Length == 1 && IsVisible(ref array[0]))
				{
					hit = array[0];
					return true;
				}
			}
			else if (Physics.Raycast(val2, ref hit, num2, num))
			{
				return true;
			}
		}
		hit = mEmpty;
		return false;
	}

	private static bool IsVisible(ref RaycastHit hit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UIPanel uIPanel = NGUITools.FindInParents<UIPanel>(((Component)hit.collider).gameObject);
		if ((Object)(object)uIPanel == (Object)null || uIPanel.IsVisible(hit.point))
		{
			return true;
		}
		return false;
	}

	public static UICamera FindCameraForLayer(int layer)
	{
		int num = 1 << layer;
		for (int i = 0; i < mList.Count; i++)
		{
			UICamera uICamera = mList[i];
			Camera val = uICamera.cachedCamera;
			if ((Object)(object)val != (Object)null && (val.cullingMask & num) != 0)
			{
				return uICamera;
			}
		}
		return null;
	}

	public static Player FindRewiredPlayerForLayer(int layer)
	{
		UICamera uICamera = FindCameraForLayer(layer);
		if ((Object)(object)uICamera != (Object)null)
		{
			return ReInput.players.GetPlayer(uICamera.inputPlayerIdx);
		}
		return null;
	}

	public Player GetRewiredPlayer()
	{
		return ReInput.players.GetPlayer(inputPlayerIdx);
	}

	public static bool IsHighlighted(GameObject go)
	{
		int num = mHighlighted.Count;
		while (num > 0)
		{
			if ((Object)(object)mHighlighted[--num].go == (Object)(object)go)
			{
				return true;
			}
		}
		return false;
	}

	private static void Highlight(GameObject go, bool highlighted)
	{
		if (!((Object)(object)go != (Object)null))
		{
			return;
		}
		int num = mHighlighted.Count;
		while (num > 0)
		{
			Highlighted highlighted2 = mHighlighted[--num];
			if (highlighted2 == null || (Object)(object)highlighted2.go == (Object)null)
			{
				mHighlighted.RemoveAt(num);
			}
			else if ((Object)(object)highlighted2.go == (Object)(object)go)
			{
				if (highlighted)
				{
					highlighted2.counter++;
				}
				else if (--highlighted2.counter < 1)
				{
					mHighlighted.Remove(highlighted2);
					Notify(go, "OnHover", false);
				}
				return;
			}
		}
		if (highlighted)
		{
			Highlighted highlighted3 = new Highlighted();
			highlighted3.go = go;
			highlighted3.counter = 1;
			mHighlighted.Add(highlighted3);
			Notify(go, "OnHover", true);
		}
	}

	public static void Notify(GameObject go, string funcName, object obj)
	{
		if ((Object)(object)go != (Object)null)
		{
			go.SendMessage(funcName, obj, (SendMessageOptions)1);
			if ((Object)(object)genericEventHandler != (Object)null && (Object)(object)genericEventHandler != (Object)(object)go)
			{
				genericEventHandler.SendMessage(funcName, obj, (SendMessageOptions)1);
			}
		}
	}

	public static MouseOrTouch GetTouch(int id)
	{
		MouseOrTouch value = null;
		if (!mTouches.TryGetValue(id, out value))
		{
			value = new MouseOrTouch();
			value.touchBegan = true;
			mTouches.Add(id, value);
		}
		return value;
	}

	public static void RemoveTouch(int id)
	{
		mTouches.Remove(id);
	}

	private void Awake()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		mList.Add(this);
		cachedCamera.eventMask = 0;
		if ((int)Application.platform == 11 || (int)Application.platform == 8)
		{
			useMouse = false;
			useTouch = true;
		}
		else if ((int)Application.platform == 25 || (int)Application.platform == 27)
		{
			useMouse = false;
			useTouch = false;
		}
		else if ((int)Application.platform == 7 || (int)Application.platform == 0)
		{
			mIsEditor = true;
		}
		mMouse[0].pos.x = Input.mousePosition.x;
		mMouse[0].pos.y = Input.mousePosition.y;
		lastTouchPosition = mMouse[0].pos;
		if (LayerMask.op_Implicit(eventReceiverMask) == -1)
		{
			eventReceiverMask = LayerMask.op_Implicit(cachedCamera.cullingMask);
		}
	}

	private void OnDestroy()
	{
		mList.Remove(this);
	}

	private void OnEnable()
	{
		mList.Sort(CompareFunc);
	}

	private void FixedUpdate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (useMouse && Application.isPlaying && handlesEvents)
		{
			hoveredObject = (Raycast(Input.mousePosition, out lastHit) ? ((Component)lastHit.collider).gameObject : fallThrough);
			if ((Object)(object)hoveredObject == (Object)null)
			{
				hoveredObject = genericEventHandler;
			}
			for (int i = 0; i < 3; i++)
			{
				mMouse[i].current = hoveredObject;
			}
		}
	}

	private void Update()
	{
		if (!Application.isPlaying || !handlesEvents)
		{
			return;
		}
		current = this;
		if (useMouse || (useTouch && mIsEditor))
		{
			ProcessMouse();
		}
		if (useTouch)
		{
			ProcessTouches();
		}
		if (onCustomInput != null)
		{
			onCustomInput();
		}
		if (useMouse && (Object)(object)mSel != (Object)null && GetRewiredPlayer().GetButtonDown(rewiredCancelActionName))
		{
			selectedObject = null;
		}
		if ((Object)(object)mSel != (Object)null)
		{
			string inputString = Input.inputString;
			if (inputString.Length > 0)
			{
				if (!stickyTooltip && (Object)(object)mTooltip != (Object)null)
				{
					ShowTooltip(val: false);
				}
				Notify(mSel, "OnInput", inputString);
			}
		}
		else
		{
			inputHasFocus = false;
		}
		if ((Object)(object)mSel != (Object)null)
		{
			ProcessOthers();
		}
		if (useMouse && (Object)(object)mHover != (Object)null)
		{
			float num = ((!string.IsNullOrEmpty(scrollAxisName)) ? Input.GetAxis(scrollAxisName) : 0f);
			if (num != 0f)
			{
				Notify(mHover, "OnScroll", num);
			}
			if (showTooltips && mTooltipTime != 0f && (mTooltipTime < Time.realtimeSinceStartup || Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303)))
			{
				mTooltip = mHover;
				ShowTooltip(val: true);
			}
		}
		current = null;
	}

	public void ProcessMouse()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		bool flag = useMouse && Time.timeScale < 0.9f;
		if (!flag)
		{
			for (int i = 0; i < 3; i++)
			{
				if (Input.GetMouseButton(i) || Input.GetMouseButtonUp(i))
				{
					flag = true;
					break;
				}
			}
		}
		mMouse[0].pos = Vector2.op_Implicit(Input.mousePosition);
		mMouse[0].delta = mMouse[0].pos - lastTouchPosition;
		bool flag2 = mMouse[0].pos != lastTouchPosition;
		lastTouchPosition = mMouse[0].pos;
		if (flag)
		{
			hoveredObject = (Raycast(Input.mousePosition, out lastHit) ? ((Component)lastHit.collider).gameObject : fallThrough);
			if ((Object)(object)hoveredObject == (Object)null)
			{
				hoveredObject = genericEventHandler;
			}
			mMouse[0].current = hoveredObject;
		}
		for (int j = 1; j < 3; j++)
		{
			mMouse[j].pos = mMouse[0].pos;
			mMouse[j].delta = mMouse[0].delta;
			mMouse[j].current = mMouse[0].current;
		}
		bool flag3 = false;
		for (int k = 0; k < 3; k++)
		{
			if (Input.GetMouseButton(k))
			{
				flag3 = true;
				break;
			}
		}
		if (flag3)
		{
			mTooltipTime = 0f;
		}
		else if ((useMouse & flag2) && (!stickyTooltip || (Object)(object)mHover != (Object)(object)mMouse[0].current))
		{
			if (mTooltipTime != 0f)
			{
				mTooltipTime = Time.realtimeSinceStartup + tooltipDelay;
			}
			else if ((Object)(object)mTooltip != (Object)null)
			{
				ShowTooltip(val: false);
			}
		}
		if (useMouse && !flag3 && (Object)(object)mHover != (Object)null && (Object)(object)mHover != (Object)(object)mMouse[0].current)
		{
			if ((Object)(object)mTooltip != (Object)null)
			{
				ShowTooltip(val: false);
			}
			Highlight(mHover, highlighted: false);
			mHover = null;
		}
		if (useMouse)
		{
			for (int l = 0; l < 3; l++)
			{
				bool mouseButtonDown = Input.GetMouseButtonDown(l);
				bool mouseButtonUp = Input.GetMouseButtonUp(l);
				currentTouch = mMouse[l];
				currentTouchID = -1 - l;
				if (mouseButtonDown)
				{
					currentTouch.pressedCam = currentCamera;
				}
				else if ((Object)(object)currentTouch.pressed != (Object)null)
				{
					currentCamera = currentTouch.pressedCam;
				}
				ProcessTouch(mouseButtonDown, mouseButtonUp);
			}
			currentTouch = null;
		}
		if (useMouse && !flag3 && (Object)(object)mHover != (Object)(object)mMouse[0].current)
		{
			mTooltipTime = Time.realtimeSinceStartup + tooltipDelay;
			mHover = mMouse[0].current;
			Highlight(mHover, highlighted: true);
		}
	}

	public void ProcessTouches()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			currentTouchID = ((!allowMultiTouch) ? 1 : touch.fingerId);
			currentTouch = GetTouch(currentTouchID);
			bool flag = (int)touch.phase == 0 || currentTouch.touchBegan;
			bool flag2 = (int)touch.phase == 4 || (int)touch.phase == 3;
			currentTouch.touchBegan = false;
			if (flag)
			{
				currentTouch.delta = Vector2.zero;
			}
			else
			{
				currentTouch.delta = touch.position - currentTouch.pos;
			}
			currentTouch.pos = touch.position;
			hoveredObject = (Raycast(Vector2.op_Implicit(currentTouch.pos), out lastHit) ? ((Component)lastHit.collider).gameObject : fallThrough);
			if ((Object)(object)hoveredObject == (Object)null)
			{
				hoveredObject = genericEventHandler;
			}
			currentTouch.current = hoveredObject;
			lastTouchPosition = currentTouch.pos;
			if (flag)
			{
				currentTouch.pressedCam = currentCamera;
			}
			else if ((Object)(object)currentTouch.pressed != (Object)null)
			{
				currentCamera = currentTouch.pressedCam;
			}
			if (touch.tapCount > 1)
			{
				currentTouch.clickTime = Time.realtimeSinceStartup;
			}
			ProcessTouch(flag, flag2);
			if (flag2)
			{
				RemoveTouch(currentTouchID);
			}
			currentTouch = null;
			if (!allowMultiTouch)
			{
				break;
			}
		}
	}

	public void ProcessOthers()
	{
		currentTouchID = -100;
		currentTouch = mController;
		inputHasFocus = (Object)(object)mSel != (Object)null && (Object)(object)mSel.GetComponent<UIInput>() != (Object)null;
		Player rewiredPlayer = GetRewiredPlayer();
		bool buttonDown = rewiredPlayer.GetButtonDown(rewiredSubmitActionName);
		bool buttonUp = rewiredPlayer.GetButtonUp(rewiredSubmitActionName);
		if (buttonDown | buttonUp)
		{
			currentTouch.current = mSel;
			ProcessTouch(buttonDown, buttonUp);
			currentTouch.current = null;
		}
		if (rewiredPlayer.GetButtonDown(rewiredVerticalActionName))
		{
			Notify(mSel, "OnKey", (object)(KeyCode)273);
		}
		else if (rewiredPlayer.GetNegativeButtonDown(rewiredVerticalActionName))
		{
			Notify(mSel, "OnKey", (object)(KeyCode)274);
		}
		if (rewiredPlayer.GetButtonDown(rewiredHorizontalActionName))
		{
			Notify(mSel, "OnKey", (object)(KeyCode)275);
		}
		else if (rewiredPlayer.GetNegativeButtonDown(rewiredHorizontalActionName))
		{
			Notify(mSel, "OnKey", (object)(KeyCode)276);
		}
		if (rewiredPlayer.GetButtonDown(rewiredCancelActionName))
		{
			Notify(mSel, "OnKey", (object)(KeyCode)27);
		}
		currentTouch = null;
	}

	public void ProcessTouch(bool pressed, bool unpressed)
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		bool flag = currentTouch == mMouse[0] || currentTouch == mMouse[1] || currentTouch == mMouse[2];
		float num = (flag ? mouseDragThreshold : touchDragThreshold);
		float num2 = (flag ? mouseClickThreshold : touchClickThreshold);
		if (pressed)
		{
			if ((Object)(object)mTooltip != (Object)null)
			{
				ShowTooltip(val: false);
			}
			currentTouch.pressStarted = true;
			Notify(currentTouch.pressed, "OnPress", false);
			currentTouch.pressed = currentTouch.current;
			currentTouch.dragged = currentTouch.current;
			currentTouch.clickNotification = ((!flag) ? ClickNotification.Always : ClickNotification.BasedOnDelta);
			currentTouch.totalDelta = Vector2.zero;
			currentTouch.dragStarted = false;
			if ((Object)(object)currentTouch.pressed != (Object)(object)mSel)
			{
				if ((Object)(object)mTooltip != (Object)null)
				{
					ShowTooltip(val: false);
				}
				selectedObject = null;
			}
			Notify(currentTouch.pressed, "OnPress", true);
		}
		else
		{
			if (!stickyPress && !unpressed && currentTouch.pressStarted && (Object)(object)currentTouch.pressed != (Object)(object)hoveredObject)
			{
				isDragging = true;
				Notify(currentTouch.pressed, "OnPress", false);
				currentTouch.pressed = hoveredObject;
				Notify(currentTouch.pressed, "OnPress", true);
				isDragging = false;
			}
			if ((Object)(object)currentTouch.pressed != (Object)null)
			{
				float magnitude = currentTouch.delta.magnitude;
				if (magnitude != 0f)
				{
					MouseOrTouch mouseOrTouch = currentTouch;
					mouseOrTouch.totalDelta += currentTouch.delta;
					magnitude = currentTouch.totalDelta.magnitude;
					if (!currentTouch.dragStarted && num < magnitude)
					{
						currentTouch.dragStarted = true;
						currentTouch.delta = currentTouch.totalDelta;
					}
					if (currentTouch.dragStarted)
					{
						if ((Object)(object)mTooltip != (Object)null)
						{
							ShowTooltip(val: false);
						}
						isDragging = true;
						bool flag2 = currentTouch.clickNotification == ClickNotification.None;
						Notify(currentTouch.dragged, "OnDrag", currentTouch.delta);
						isDragging = false;
						if (flag2)
						{
							currentTouch.clickNotification = ClickNotification.None;
						}
						else if (currentTouch.clickNotification == ClickNotification.BasedOnDelta && num2 < magnitude)
						{
							currentTouch.clickNotification = ClickNotification.None;
						}
					}
				}
			}
		}
		if (!unpressed)
		{
			return;
		}
		currentTouch.pressStarted = false;
		if ((Object)(object)mTooltip != (Object)null)
		{
			ShowTooltip(val: false);
		}
		if ((Object)(object)currentTouch.pressed != (Object)null)
		{
			Notify(currentTouch.pressed, "OnPress", false);
			if (useMouse && (Object)(object)currentTouch.pressed == (Object)(object)mHover)
			{
				Notify(currentTouch.pressed, "OnHover", true);
			}
			if ((Object)(object)currentTouch.dragged == (Object)(object)currentTouch.current || (currentTouch.clickNotification != ClickNotification.None && currentTouch.totalDelta.magnitude < num))
			{
				if ((Object)(object)currentTouch.pressed != (Object)(object)mSel)
				{
					mSel = currentTouch.pressed;
					Notify(currentTouch.pressed, "OnSelect", true);
				}
				else
				{
					mSel = currentTouch.pressed;
				}
				if (currentTouch.clickNotification != ClickNotification.None)
				{
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					Notify(currentTouch.pressed, "OnClick", null);
					if (currentTouch.clickTime + 0.35f > realtimeSinceStartup)
					{
						Notify(currentTouch.pressed, "OnDoubleClick", null);
					}
					currentTouch.clickTime = realtimeSinceStartup;
				}
			}
			else
			{
				Notify(currentTouch.current, "OnDrop", currentTouch.dragged);
			}
		}
		currentTouch.dragStarted = false;
		currentTouch.pressed = null;
		currentTouch.dragged = null;
	}

	public void ShowTooltip(bool val)
	{
		mTooltipTime = 0f;
		Notify(mTooltip, "OnTooltip", val);
		if (!val)
		{
			mTooltip = null;
		}
	}

	public UICamera()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}

	static UICamera()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
	}
}
