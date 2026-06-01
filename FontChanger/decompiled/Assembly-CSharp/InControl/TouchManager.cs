using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace InControl
{
	// Token: 0x0200032A RID: 810
	[ExecuteInEditMode]
	public class TouchManager : SingletonMonoBehavior<TouchManager>
	{
		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x06002365 RID: 9061 RVA: 0x000BF050 File Offset: 0x000BD250
		// (remove) Token: 0x06002366 RID: 9062 RVA: 0x000BF084 File Offset: 0x000BD284
		public static event Action OnSetup;

		// Token: 0x06002367 RID: 9063 RVA: 0x000BF0B7 File Offset: 0x000BD2B7
		protected TouchManager()
		{
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000BF0D4 File Offset: 0x000BD2D4
		private void OnEnable()
		{
			if (base.GetComponent<InControlManager>() == null)
			{
				Debug.LogError("Touch Manager component can only be added to the InControl Manager object.");
				Object.DestroyImmediate(this);
				return;
			}
			if (base.EnforceSingleton)
			{
				return;
			}
			this.touchControls = base.GetComponentsInChildren<TouchControl>(true);
			if (Application.isPlaying)
			{
				InputManager.OnSetup += this.Setup;
				InputManager.OnUpdateDevices += this.UpdateDevice;
				InputManager.OnCommitDevices += this.CommitDevice;
			}
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000BF150 File Offset: 0x000BD350
		private void OnDisable()
		{
			if (Application.isPlaying)
			{
				InputManager.OnSetup -= this.Setup;
				InputManager.OnUpdateDevices -= this.UpdateDevice;
				InputManager.OnCommitDevices -= this.CommitDevice;
			}
			this.Reset();
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000BF19D File Offset: 0x000BD39D
		private void Setup()
		{
			this.UpdateScreenSize(this.GetCurrentScreenSize());
			this.CreateDevice();
			this.CreateTouches();
			if (TouchManager.OnSetup != null)
			{
				TouchManager.OnSetup();
				TouchManager.OnSetup = null;
			}
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000BF1CE File Offset: 0x000BD3CE
		private void Reset()
		{
			this.device = null;
			this.mouseTouch = null;
			this.cachedTouches = null;
			this.activeTouches = null;
			this.readOnlyActiveTouches = null;
			this.touchControls = null;
			TouchManager.OnSetup = null;
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000BF200 File Offset: 0x000BD400
		private IEnumerator UpdateScreenSizeAtEndOfFrame()
		{
			yield return new WaitForEndOfFrame();
			this.UpdateScreenSize(this.GetCurrentScreenSize());
			yield return null;
			yield break;
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x000BF210 File Offset: 0x000BD410
		private void Update()
		{
			Vector2 currentScreenSize = this.GetCurrentScreenSize();
			if (!this.isReady)
			{
				base.StartCoroutine(this.UpdateScreenSizeAtEndOfFrame());
				this.UpdateScreenSize(currentScreenSize);
				this.isReady = true;
				return;
			}
			if (this.screenSize != currentScreenSize)
			{
				this.UpdateScreenSize(currentScreenSize);
			}
			if (TouchManager.OnSetup != null)
			{
				TouchManager.OnSetup();
				TouchManager.OnSetup = null;
			}
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x000BF274 File Offset: 0x000BD474
		private void CreateDevice()
		{
			this.device = new TouchInputDevice();
			this.device.AddControl(InputControlType.LeftStickLeft, "LeftStickLeft");
			this.device.AddControl(InputControlType.LeftStickRight, "LeftStickRight");
			this.device.AddControl(InputControlType.LeftStickUp, "LeftStickUp");
			this.device.AddControl(InputControlType.LeftStickDown, "LeftStickDown");
			this.device.AddControl(InputControlType.RightStickLeft, "RightStickLeft");
			this.device.AddControl(InputControlType.RightStickRight, "RightStickRight");
			this.device.AddControl(InputControlType.RightStickUp, "RightStickUp");
			this.device.AddControl(InputControlType.RightStickDown, "RightStickDown");
			this.device.AddControl(InputControlType.DPadUp, "DPadUp");
			this.device.AddControl(InputControlType.DPadDown, "DPadDown");
			this.device.AddControl(InputControlType.DPadLeft, "DPadLeft");
			this.device.AddControl(InputControlType.DPadRight, "DPadRight");
			this.device.AddControl(InputControlType.LeftTrigger, "LeftTrigger");
			this.device.AddControl(InputControlType.RightTrigger, "RightTrigger");
			this.device.AddControl(InputControlType.LeftBumper, "LeftBumper");
			this.device.AddControl(InputControlType.RightBumper, "RightBumper");
			for (InputControlType inputControlType = InputControlType.Action1; inputControlType <= InputControlType.Action4; inputControlType++)
			{
				this.device.AddControl(inputControlType, inputControlType.ToString());
			}
			this.device.AddControl(InputControlType.Menu, "Menu");
			for (InputControlType inputControlType2 = InputControlType.Button0; inputControlType2 <= InputControlType.Button19; inputControlType2++)
			{
				this.device.AddControl(inputControlType2, inputControlType2.ToString());
			}
			InputManager.AttachDevice(this.device);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000BF429 File Offset: 0x000BD629
		private void UpdateDevice(ulong updateTick, float deltaTime)
		{
			this.UpdateTouches(updateTick, deltaTime);
			this.SubmitControlStates(updateTick, deltaTime);
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000BF43B File Offset: 0x000BD63B
		private void CommitDevice(ulong updateTick, float deltaTime)
		{
			this.CommitControlStates(updateTick, deltaTime);
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x000BF448 File Offset: 0x000BD648
		private void SubmitControlStates(ulong updateTick, float deltaTime)
		{
			int num = this.touchControls.Length;
			for (int i = 0; i < num; i++)
			{
				TouchControl touchControl = this.touchControls[i];
				if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
				{
					touchControl.SubmitControlState(updateTick, deltaTime);
				}
			}
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000BF490 File Offset: 0x000BD690
		private void CommitControlStates(ulong updateTick, float deltaTime)
		{
			int num = this.touchControls.Length;
			for (int i = 0; i < num; i++)
			{
				TouchControl touchControl = this.touchControls[i];
				if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
				{
					touchControl.CommitControlState(updateTick, deltaTime);
				}
			}
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000BF4D8 File Offset: 0x000BD6D8
		private void UpdateScreenSize(Vector2 currentScreenSize)
		{
			this.touchCamera.rect = new Rect(0f, 0f, 0.99f, 1f);
			this.touchCamera.rect = new Rect(0f, 0f, 1f, 1f);
			this.screenSize = currentScreenSize;
			this.halfScreenSize = this.screenSize / 2f;
			this.viewSize = this.ConvertViewToWorldPoint(Vector2.one) * 0.02f;
			this.percentToWorld = Mathf.Min(this.viewSize.x, this.viewSize.y);
			this.halfPercentToWorld = this.percentToWorld / 2f;
			if (this.touchCamera != null)
			{
				this.halfPixelToWorld = this.touchCamera.orthographicSize / this.screenSize.y;
				this.pixelToWorld = this.halfPixelToWorld * 2f;
			}
			if (this.touchControls != null)
			{
				int num = this.touchControls.Length;
				for (int i = 0; i < num; i++)
				{
					this.touchControls[i].ConfigureControl();
				}
			}
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000BF600 File Offset: 0x000BD800
		private void CreateTouches()
		{
			this.cachedTouches = new TouchPool();
			this.mouseTouch = new Touch();
			this.mouseTouch.fingerId = Touch.FingerID_Mouse;
			this.activeTouches = new List<Touch>(32);
			this.readOnlyActiveTouches = new ReadOnlyCollection<Touch>(this.activeTouches);
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000BF654 File Offset: 0x000BD854
		private void UpdateTouches(ulong updateTick, float deltaTime)
		{
			this.activeTouches.Clear();
			this.cachedTouches.FreeEndedTouches();
			if (this.mouseTouch.SetWithMouseData(updateTick, deltaTime))
			{
				this.activeTouches.Add(this.mouseTouch);
			}
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				Touch touch2 = this.cachedTouches.FindOrCreateTouch(touch.fingerId);
				touch2.SetWithTouchData(touch, updateTick, deltaTime);
				this.activeTouches.Add(touch2);
			}
			int count = this.cachedTouches.Touches.Count;
			for (int j = 0; j < count; j++)
			{
				Touch touch3 = this.cachedTouches.Touches[j];
				if (touch3.phase != TouchPhase.Ended && touch3.updateTick != updateTick)
				{
					touch3.phase = TouchPhase.Ended;
					this.activeTouches.Add(touch3);
				}
			}
			this.InvokeTouchEvents();
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x000BF73C File Offset: 0x000BD93C
		private void SendTouchBegan(Touch touch)
		{
			int num = this.touchControls.Length;
			for (int i = 0; i < num; i++)
			{
				TouchControl touchControl = this.touchControls[i];
				if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
				{
					touchControl.TouchBegan(touch);
				}
			}
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000BF784 File Offset: 0x000BD984
		private void SendTouchMoved(Touch touch)
		{
			int num = this.touchControls.Length;
			for (int i = 0; i < num; i++)
			{
				TouchControl touchControl = this.touchControls[i];
				if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
				{
					touchControl.TouchMoved(touch);
				}
			}
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000BF7CC File Offset: 0x000BD9CC
		private void SendTouchEnded(Touch touch)
		{
			int num = this.touchControls.Length;
			for (int i = 0; i < num; i++)
			{
				TouchControl touchControl = this.touchControls[i];
				if (touchControl.enabled && touchControl.gameObject.activeInHierarchy)
				{
					touchControl.TouchEnded(touch);
				}
			}
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x000BF814 File Offset: 0x000BDA14
		private void InvokeTouchEvents()
		{
			int count = this.activeTouches.Count;
			if (this.enableControlsOnTouch && count > 0 && !this.controlsEnabled)
			{
				TouchManager.Device.RequestActivation();
				this.controlsEnabled = true;
			}
			for (int i = 0; i < count; i++)
			{
				Touch touch = this.activeTouches[i];
				switch (touch.phase)
				{
				case TouchPhase.Began:
					this.SendTouchBegan(touch);
					break;
				case TouchPhase.Moved:
					this.SendTouchMoved(touch);
					break;
				case TouchPhase.Ended:
					this.SendTouchEnded(touch);
					break;
				case TouchPhase.Canceled:
					this.SendTouchEnded(touch);
					break;
				}
			}
		}

		// Token: 0x0600237A RID: 9082 RVA: 0x000BF8B0 File Offset: 0x000BDAB0
		private bool TouchCameraIsValid()
		{
			return !(this.touchCamera == null) && !Utility.IsZero(this.touchCamera.orthographicSize) && (!Utility.IsZero(this.touchCamera.rect.width) || !Utility.IsZero(this.touchCamera.rect.height)) && (!Utility.IsZero(this.touchCamera.pixelRect.width) || !Utility.IsZero(this.touchCamera.pixelRect.height));
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x000BF950 File Offset: 0x000BDB50
		private Vector3 ConvertScreenToWorldPoint(Vector2 point)
		{
			if (this.TouchCameraIsValid())
			{
				return this.touchCamera.ScreenToWorldPoint(new Vector3(point.x, point.y, -this.touchCamera.transform.position.z));
			}
			return Vector3.zero;
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x000BF9A0 File Offset: 0x000BDBA0
		private Vector3 ConvertViewToWorldPoint(Vector2 point)
		{
			if (this.TouchCameraIsValid())
			{
				return this.touchCamera.ViewportToWorldPoint(new Vector3(point.x, point.y, -this.touchCamera.transform.position.z));
			}
			return Vector3.zero;
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x000BF9F0 File Offset: 0x000BDBF0
		private Vector3 ConvertScreenToViewPoint(Vector2 point)
		{
			if (this.TouchCameraIsValid())
			{
				return this.touchCamera.ScreenToViewportPoint(new Vector3(point.x, point.y, -this.touchCamera.transform.position.z));
			}
			return Vector3.zero;
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x000BFA3D File Offset: 0x000BDC3D
		private Vector2 GetCurrentScreenSize()
		{
			if (this.TouchCameraIsValid())
			{
				return new Vector2((float)this.touchCamera.pixelWidth, (float)this.touchCamera.pixelHeight);
			}
			return new Vector2((float)Screen.width, (float)Screen.height);
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600237F RID: 9087 RVA: 0x000BFA76 File Offset: 0x000BDC76
		// (set) Token: 0x06002380 RID: 9088 RVA: 0x000BFA80 File Offset: 0x000BDC80
		public bool controlsEnabled
		{
			get
			{
				return this._controlsEnabled;
			}
			set
			{
				if (this._controlsEnabled != value)
				{
					int num = this.touchControls.Length;
					for (int i = 0; i < num; i++)
					{
						this.touchControls[i].enabled = value;
					}
					this._controlsEnabled = value;
				}
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06002381 RID: 9089 RVA: 0x000BFAC0 File Offset: 0x000BDCC0
		public static ReadOnlyCollection<Touch> Touches
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.readOnlyActiveTouches;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06002382 RID: 9090 RVA: 0x000BFACC File Offset: 0x000BDCCC
		public static int TouchCount
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.activeTouches.Count;
			}
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x000BFADD File Offset: 0x000BDCDD
		public static Touch GetTouch(int touchIndex)
		{
			return SingletonMonoBehavior<TouchManager>.Instance.activeTouches[touchIndex];
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x000BFAEF File Offset: 0x000BDCEF
		public static Touch GetTouchByFingerId(int fingerId)
		{
			return SingletonMonoBehavior<TouchManager>.Instance.cachedTouches.FindTouch(fingerId);
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x000BFB01 File Offset: 0x000BDD01
		public static Vector3 ScreenToWorldPoint(Vector2 point)
		{
			return SingletonMonoBehavior<TouchManager>.Instance.ConvertScreenToWorldPoint(point);
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x000BFB0E File Offset: 0x000BDD0E
		public static Vector3 ViewToWorldPoint(Vector2 point)
		{
			return SingletonMonoBehavior<TouchManager>.Instance.ConvertViewToWorldPoint(point);
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x000BFB1B File Offset: 0x000BDD1B
		public static Vector3 ScreenToViewPoint(Vector2 point)
		{
			return SingletonMonoBehavior<TouchManager>.Instance.ConvertScreenToViewPoint(point);
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x000BFB28 File Offset: 0x000BDD28
		public static float ConvertToWorld(float value, TouchUnitType unitType)
		{
			return value * ((unitType == TouchUnitType.Pixels) ? TouchManager.PixelToWorld : TouchManager.PercentToWorld);
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x000BFB3C File Offset: 0x000BDD3C
		public static Rect PercentToWorldRect(Rect rect)
		{
			return new Rect((rect.xMin - 50f) * TouchManager.ViewSize.x, (rect.yMin - 50f) * TouchManager.ViewSize.y, rect.width * TouchManager.ViewSize.x, rect.height * TouchManager.ViewSize.y);
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x000BFBA4 File Offset: 0x000BDDA4
		public static Rect PixelToWorldRect(Rect rect)
		{
			return new Rect(Mathf.Round(rect.xMin - TouchManager.HalfScreenSize.x) * TouchManager.PixelToWorld, Mathf.Round(rect.yMin - TouchManager.HalfScreenSize.y) * TouchManager.PixelToWorld, Mathf.Round(rect.width) * TouchManager.PixelToWorld, Mathf.Round(rect.height) * TouchManager.PixelToWorld);
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x000BFC14 File Offset: 0x000BDE14
		public static Rect ConvertToWorld(Rect rect, TouchUnitType unitType)
		{
			if (unitType != TouchUnitType.Pixels)
			{
				return TouchManager.PercentToWorldRect(rect);
			}
			return TouchManager.PixelToWorldRect(rect);
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x000BFC27 File Offset: 0x000BDE27
		public static Camera Camera
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.touchCamera;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x000BFC33 File Offset: 0x000BDE33
		public static InputDevice Device
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.device;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x000BFC3F File Offset: 0x000BDE3F
		public static Vector3 ViewSize
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.viewSize;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600238F RID: 9103 RVA: 0x000BFC4B File Offset: 0x000BDE4B
		public static float PercentToWorld
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.percentToWorld;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x000BFC57 File Offset: 0x000BDE57
		public static float HalfPercentToWorld
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.halfPercentToWorld;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x000BFC63 File Offset: 0x000BDE63
		public static float PixelToWorld
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.pixelToWorld;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x000BFC6F File Offset: 0x000BDE6F
		public static float HalfPixelToWorld
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.halfPixelToWorld;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x000BFC7B File Offset: 0x000BDE7B
		public static Vector2 ScreenSize
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.screenSize;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x000BFC87 File Offset: 0x000BDE87
		public static Vector2 HalfScreenSize
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.halfScreenSize;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06002395 RID: 9109 RVA: 0x000BFC93 File Offset: 0x000BDE93
		public static TouchManager.GizmoShowOption ControlsShowGizmos
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.controlsShowGizmos;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x000BFC9F File Offset: 0x000BDE9F
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x000BFCAB File Offset: 0x000BDEAB
		public static bool ControlsEnabled
		{
			get
			{
				return SingletonMonoBehavior<TouchManager>.Instance.controlsEnabled;
			}
			set
			{
				SingletonMonoBehavior<TouchManager>.Instance.controlsEnabled = value;
			}
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x000BFCB8 File Offset: 0x000BDEB8
		public static implicit operator bool(TouchManager instance)
		{
			return instance != null;
		}

		// Token: 0x04001E08 RID: 7688
		[Space(10f)]
		public Camera touchCamera;

		// Token: 0x04001E09 RID: 7689
		public TouchManager.GizmoShowOption controlsShowGizmos = TouchManager.GizmoShowOption.Always;

		// Token: 0x04001E0A RID: 7690
		[HideInInspector]
		public bool enableControlsOnTouch;

		// Token: 0x04001E0B RID: 7691
		[SerializeField]
		[HideInInspector]
		private bool _controlsEnabled = true;

		// Token: 0x04001E0C RID: 7692
		[HideInInspector]
		public int controlsLayer = 5;

		// Token: 0x04001E0E RID: 7694
		private InputDevice device;

		// Token: 0x04001E0F RID: 7695
		private Vector3 viewSize;

		// Token: 0x04001E10 RID: 7696
		private Vector2 screenSize;

		// Token: 0x04001E11 RID: 7697
		private Vector2 halfScreenSize;

		// Token: 0x04001E12 RID: 7698
		private float percentToWorld;

		// Token: 0x04001E13 RID: 7699
		private float halfPercentToWorld;

		// Token: 0x04001E14 RID: 7700
		private float pixelToWorld;

		// Token: 0x04001E15 RID: 7701
		private float halfPixelToWorld;

		// Token: 0x04001E16 RID: 7702
		private TouchControl[] touchControls;

		// Token: 0x04001E17 RID: 7703
		private TouchPool cachedTouches;

		// Token: 0x04001E18 RID: 7704
		private List<Touch> activeTouches;

		// Token: 0x04001E19 RID: 7705
		private ReadOnlyCollection<Touch> readOnlyActiveTouches;

		// Token: 0x04001E1A RID: 7706
		private Vector2 lastMousePosition;

		// Token: 0x04001E1B RID: 7707
		private bool isReady;

		// Token: 0x04001E1C RID: 7708
		private Touch mouseTouch;

		// Token: 0x02000620 RID: 1568
		public enum GizmoShowOption
		{
			// Token: 0x04003184 RID: 12676
			Never,
			// Token: 0x04003185 RID: 12677
			WhenSelected,
			// Token: 0x04003186 RID: 12678
			UnlessPlaying,
			// Token: 0x04003187 RID: 12679
			Always
		}
	}
}
