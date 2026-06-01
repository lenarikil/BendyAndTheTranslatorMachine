using System;
using UnityEngine;

namespace TMG.Core
{
	// Token: 0x020002D2 RID: 722
	public class TMGMonoBehaviour : MonoBehaviour, IDisposable
	{
		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x000B2678 File Offset: 0x000B0878
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x000B2680 File Offset: 0x000B0880
		public bool IsDisposed { get; private set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x000B2689 File Offset: 0x000B0889
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x000B2691 File Offset: 0x000B0891
		public bool IsDestroyed { get; private set; }

		// Token: 0x06001F70 RID: 8048 RVA: 0x000B269A File Offset: 0x000B089A
		public void Awake()
		{
			if (this.m_IsAwake)
			{
				return;
			}
			this.Init();
			this.m_IsAwake = true;
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x000B26B2 File Offset: 0x000B08B2
		public void Start()
		{
			if (this.m_IsStart)
			{
				return;
			}
			this.InitOnComplete();
			this.m_IsStart = true;
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x000B26CA File Offset: 0x000B08CA
		public virtual void Init()
		{
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x000B26CC File Offset: 0x000B08CC
		public virtual void InitOnComplete()
		{
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x000B26CE File Offset: 0x000B08CE
		public virtual void OnEnable()
		{
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x000B26D0 File Offset: 0x000B08D0
		public virtual void OnDisable()
		{
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x000B26D2 File Offset: 0x000B08D2
		protected virtual void OnDisposed()
		{
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x000B26D4 File Offset: 0x000B08D4
		public new Transform transform
		{
			get
			{
				if (!this.m_Transform)
				{
					this.m_Transform = base.transform;
				}
				return this.m_Transform;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x000B26F5 File Offset: 0x000B08F5
		public new GameObject gameObject
		{
			get
			{
				if (!this.m_GameObject)
				{
					this.m_GameObject = base.gameObject;
				}
				return this.m_GameObject;
			}
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000B2716 File Offset: 0x000B0916
		public void SetParentAndAlign(Transform parent)
		{
			this.transform.SetParent(parent);
			this.transform.localPosition = Vector3.zero;
			this.transform.localEulerAngles = Vector3.zero;
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000B2744 File Offset: 0x000B0944
		public void SetParentAndAlignWithScale(Transform parent)
		{
			this.SetParentAndAlign(parent);
			this.transform.localScale = Vector3.one;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x000B275D File Offset: 0x000B095D
		protected void DebugLog(string message)
		{
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x000B2760 File Offset: 0x000B0960
		public void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			this.OnDisposed();
			this.IsDisposed = true;
			GC.SuppressFinalize(this);
			if (!this.IsDestroyed)
			{
				this.IsDestroyed = true;
				if (this.m_IsComponent)
				{
					Object.Destroy(this);
					return;
				}
				Object.Destroy(this.gameObject);
			}
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000B27B2 File Offset: 0x000B09B2
		public void OnDestroy()
		{
			if (!this.IsDestroyed)
			{
				this.IsDestroyed = true;
				this.Dispose();
			}
		}

		// Token: 0x04001AB0 RID: 6832
		protected bool m_IsAwake;

		// Token: 0x04001AB1 RID: 6833
		protected bool m_IsStart;

		// Token: 0x04001AB2 RID: 6834
		protected bool m_IsComponent;

		// Token: 0x04001AB3 RID: 6835
		private Transform m_Transform;

		// Token: 0x04001AB4 RID: 6836
		private GameObject m_GameObject;
	}
}
