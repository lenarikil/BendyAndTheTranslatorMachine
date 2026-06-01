using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
	// Token: 0x020004DD RID: 1245
	public static class DOTweenModuleUtils
	{
		// Token: 0x060028EA RID: 10474 RVA: 0x00100485 File Offset: 0x000FE685
		public static void Init()
		{
			if (DOTweenModuleUtils._initialized)
			{
				return;
			}
			DOTweenModuleUtils._initialized = true;
			DOTweenExternalCommand.SetOrientationOnPath += DOTweenModuleUtils.Physics.SetOrientationOnPath;
		}

		// Token: 0x04001FFD RID: 8189
		private static bool _initialized;

		// Token: 0x0200068C RID: 1676
		public static class Physics
		{
			// Token: 0x06002DEB RID: 11755 RVA: 0x0010A668 File Offset: 0x00108868
			public static void SetOrientationOnPath(PathOptions options, Tween t, Quaternion newRot, Transform trans)
			{
				if (options.isRigidbody)
				{
					((Rigidbody)t.target).rotation = newRot;
					return;
				}
				trans.rotation = newRot;
			}

			// Token: 0x06002DEC RID: 11756 RVA: 0x0010A68B File Offset: 0x0010888B
			public static bool HasRigidbody2D(Component target)
			{
				return target.GetComponent<Rigidbody2D>() != null;
			}

			// Token: 0x06002DED RID: 11757 RVA: 0x0010A699 File Offset: 0x00108899
			public static bool HasRigidbody(Component target)
			{
				return target.GetComponent<Rigidbody>() != null;
			}

			// Token: 0x06002DEE RID: 11758 RVA: 0x0010A6A8 File Offset: 0x001088A8
			public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
			{
				Rigidbody rigidbody = (tweenRigidbody ? target.GetComponent<Rigidbody>() : null);
				TweenerCore<Vector3, Path, PathOptions> tweenerCore;
				if (tweenRigidbody && rigidbody != null)
				{
					tweenerCore = (isLocal ? rigidbody.DOLocalPath(path, duration, pathMode) : rigidbody.DOPath(path, duration, pathMode));
				}
				else
				{
					tweenerCore = (isLocal ? target.transform.DOLocalPath(path, duration, pathMode) : target.transform.DOPath(path, duration, pathMode));
				}
				return tweenerCore;
			}
		}
	}
}
