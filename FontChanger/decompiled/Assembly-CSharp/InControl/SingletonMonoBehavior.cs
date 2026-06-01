using System;
using System.Linq;
using UnityEngine;

namespace InControl
{
	// Token: 0x020003CE RID: 974
	public abstract class SingletonMonoBehavior<TComponent> : MonoBehaviour where TComponent : MonoBehaviour
	{
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x000DB87C File Offset: 0x000D9A7C
		public static TComponent Instance
		{
			get
			{
				object obj = SingletonMonoBehavior<TComponent>.lockObject;
				TComponent tcomponent;
				lock (obj)
				{
					if (SingletonMonoBehavior<TComponent>.hasInstance)
					{
						tcomponent = SingletonMonoBehavior<TComponent>.instance;
					}
					else
					{
						SingletonMonoBehavior<TComponent>.instance = SingletonMonoBehavior<TComponent>.FindFirstInstance();
						if (SingletonMonoBehavior<TComponent>.instance == null)
						{
							string text = "The instance of singleton component ";
							Type typeFromHandle = typeof(TComponent);
							throw new Exception(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + " was requested, but it doesn't appear to exist in the scene.");
						}
						SingletonMonoBehavior<TComponent>.hasInstance = true;
						SingletonMonoBehavior<TComponent>.instanceId = SingletonMonoBehavior<TComponent>.instance.GetInstanceID();
						tcomponent = SingletonMonoBehavior<TComponent>.instance;
					}
				}
				return tcomponent;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x000DB92C File Offset: 0x000D9B2C
		protected bool EnforceSingleton
		{
			get
			{
				if (base.GetInstanceID() == SingletonMonoBehavior<TComponent>.Instance.GetInstanceID())
				{
					return false;
				}
				if (Application.isPlaying)
				{
					base.enabled = false;
				}
				return true;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x000DB958 File Offset: 0x000D9B58
		protected bool IsTheSingleton
		{
			get
			{
				object obj = SingletonMonoBehavior<TComponent>.lockObject;
				bool flag2;
				lock (obj)
				{
					flag2 = base.GetInstanceID() == SingletonMonoBehavior<TComponent>.instanceId;
				}
				return flag2;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x000DB9A0 File Offset: 0x000D9BA0
		protected bool IsNotTheSingleton
		{
			get
			{
				object obj = SingletonMonoBehavior<TComponent>.lockObject;
				bool flag2;
				lock (obj)
				{
					flag2 = base.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId;
				}
				return flag2;
			}
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000DB9EC File Offset: 0x000D9BEC
		private static TComponent[] FindInstances()
		{
			TComponent[] array = Object.FindObjectsOfType<TComponent>();
			Array.Sort<TComponent>(array, (TComponent a, TComponent b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
			return array;
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000DBA18 File Offset: 0x000D9C18
		private static TComponent FindFirstInstance()
		{
			TComponent[] array = SingletonMonoBehavior<TComponent>.FindInstances();
			if (array.Length == 0)
			{
				return default(TComponent);
			}
			return array[0];
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000DBA40 File Offset: 0x000D9C40
		protected virtual void Awake()
		{
			if (Application.isPlaying && SingletonMonoBehavior<TComponent>.Instance)
			{
				if (base.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId)
				{
					base.enabled = false;
				}
				foreach (TComponent tcomponent in from o in SingletonMonoBehavior<TComponent>.FindInstances()
					where o.GetInstanceID() != SingletonMonoBehavior<TComponent>.instanceId
					select o)
				{
					tcomponent.enabled = false;
				}
			}
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000DBAE0 File Offset: 0x000D9CE0
		protected virtual void OnDestroy()
		{
			object obj = SingletonMonoBehavior<TComponent>.lockObject;
			lock (obj)
			{
				if (base.GetInstanceID() == SingletonMonoBehavior<TComponent>.instanceId)
				{
					SingletonMonoBehavior<TComponent>.hasInstance = false;
				}
			}
		}

		// Token: 0x04001E96 RID: 7830
		private static TComponent instance;

		// Token: 0x04001E97 RID: 7831
		private static bool hasInstance;

		// Token: 0x04001E98 RID: 7832
		private static int instanceId;

		// Token: 0x04001E99 RID: 7833
		private static readonly object lockObject = new object();
	}
}
