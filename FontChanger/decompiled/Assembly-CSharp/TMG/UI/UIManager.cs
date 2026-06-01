using System;
using System.Collections.Generic;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

namespace TMG.UI
{
	// Token: 0x020002C6 RID: 710
	public class UIManager : TMGMonoBehaviour
	{
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000B099D File Offset: 0x000AEB9D
		// (set) Token: 0x06001ED5 RID: 7893 RVA: 0x000B09A5 File Offset: 0x000AEBA5
		public Camera Camera { get; private set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000B09AE File Offset: 0x000AEBAE
		// (set) Token: 0x06001ED7 RID: 7895 RVA: 0x000B09B6 File Offset: 0x000AEBB6
		public Dictionary<string, UILayer> UILayers { get; private set; }

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000B09BF File Offset: 0x000AEBBF
		public static UIManager Create(object _data = null)
		{
			return new GameObject("[UI MANAGER]").AddComponent<UIManager>();
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000B09D0 File Offset: 0x000AEBD0
		public override void Init()
		{
			base.Init();
			Object.DontDestroyOnLoad(base.gameObject);
			GameObject.FindGameObjectWithTag("UIVisualControls").transform.SetParent(base.transform);
			this.Camera = GameObject.FindGameObjectWithTag("UICamera").GetComponent<Camera>();
			this.UILayers = new Dictionary<string, UILayer>();
			this.UILayers.Add("VIEW", UILayer.Create("VIEW", 0f, base.transform));
			this.UILayers.Add("BORDERS", UILayer.Create("BORDERS", -20f, base.transform));
			this.UILayers.Add("CROSSHAIR", UILayer.Create("CROSSHAIR", -40f, base.transform));
			this.UILayers.Add("MODAL", UILayer.Create("MODAL", -80f, base.transform));
			this.UILayers.Add("PAUSE", UILayer.Create("PAUSE", -260f, base.transform));
			this.UILayers.Add("OBJECTIVE", UILayer.Create("OBJECTIVE", -120f, base.transform));
			this.UILayers.Add("NOTIFICATIONS", UILayer.Create("NOTIFICATIONS", -140f, base.transform));
			this.UILayers.Add("PROMPT", UILayer.Create("PROMPT", -160f, base.transform));
			this.UILayers.Add("LOADER", UILayer.Create("LOADER", -180f, base.transform));
			this.UILayers.Add("BLOCKER", UILayer.Create("BLOCKER", -200f, base.transform));
			this.UILayers.Add("CHAPTERTITLE", UILayer.Create("CHAPTERTITLE", -220f, base.transform));
			this.UILayers.Add("SUBTITLES", UILayer.Create("SUBTITLES", -240f, base.transform));
			this.UILayers.Add("ASYNC LOADER", UILayer.Create("ASYNC LOADER", -300f, base.transform));
			this.UILayers.Add("ERROR", UILayer.Create("ERROR", -800f, base.transform));
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x000B0C2E File Offset: 0x000AEE2E
		public void Update()
		{
			if (GameManager.Instance.isPauseReady && PlayerInput.Pause())
			{
				if (!GameManager.Instance.isPaused)
				{
					GameManager.Instance.Pause();
					return;
				}
				GameManager.Instance.Unpause();
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000B0C64 File Offset: 0x000AEE64
		public T Show<T>(string assetKey, string layer, object data = null)
		{
			GameObject gameObject = Object.Instantiate<GameObject>(GameManager.Instance.AssetManager.GetAsset<GameObject>(assetKey));
			UILayer uilayer = this.UILayers[layer];
			gameObject.transform.position = uilayer.transform.position;
			gameObject.transform.eulerAngles = uilayer.transform.eulerAngles;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.SetParent(uilayer.transform);
			T component = gameObject.GetComponent<T>();
			(component as BaseUIController).InitController(data);
			(component as BaseUIController).PlayIn();
			return component;
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x000B0D06 File Offset: 0x000AEF06
		protected override void OnDisposed()
		{
			base.OnDisposed();
		}
	}
}
