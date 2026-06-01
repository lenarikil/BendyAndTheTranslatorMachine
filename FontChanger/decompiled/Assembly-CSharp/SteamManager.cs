using System;
using System.Text;
using Steamworks;
using TMG.Core;
using UnityEngine;

// Token: 0x020001D9 RID: 473
[DisallowMultipleComponent]
public class SteamManager : TMGMonoBehaviour
{
	// Token: 0x17000171 RID: 369
	// (get) Token: 0x06001419 RID: 5145 RVA: 0x0006DA68 File Offset: 0x0006BC68
	// (set) Token: 0x0600141A RID: 5146 RVA: 0x0006DA70 File Offset: 0x0006BC70
	public bool IsInitialized { get; private set; }

	// Token: 0x0600141B RID: 5147 RVA: 0x0006DA79 File Offset: 0x0006BC79
	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x0006DA7C File Offset: 0x0006BC7C
	public override void Init()
	{
		if (SteamManager.s_EverInialized)
		{
			throw new Exception("Tried to Initialize the SteamAPI twice in one session!");
		}
		Object.DontDestroyOnLoad(base.gameObject);
		if (!Packsize.Test())
		{
			this.SteamDebug("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.", this);
		}
		if (!DllCheck.Test())
		{
			this.SteamDebug("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.", this);
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(AppId_t.Invalid))
			{
				Application.Quit();
				return;
			}
		}
		catch (DllNotFoundException ex)
		{
			string text = "[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.\n";
			DllNotFoundException ex2 = ex;
			this.SteamDebug(text + ((ex2 != null) ? ex2.ToString() : null), this);
			Application.Quit();
			return;
		}
		this.IsInitialized = SteamAPI.Init();
		if (!this.IsInitialized)
		{
			this.SteamDebug("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.", this);
			return;
		}
		SteamUserStats.RequestCurrentStats();
		SteamManager.s_EverInialized = true;
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x0006DB44 File Offset: 0x0006BD44
	public override void OnEnable()
	{
		if (!this.IsInitialized)
		{
			return;
		}
		if (this.m_SteamAPIWarningMessageHook == null)
		{
			this.m_SteamAPIWarningMessageHook = new SteamAPIWarningMessageHook_t(SteamManager.SteamAPIDebugTextHook);
			SteamClient.SetWarningMessageHook(this.m_SteamAPIWarningMessageHook);
		}
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x0006DB74 File Offset: 0x0006BD74
	private void Update()
	{
		if (!this.IsInitialized)
		{
			return;
		}
		SteamAPI.RunCallbacks();
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x0006DB84 File Offset: 0x0006BD84
	private void SteamDebug(object message, Object context)
	{
	}

	// Token: 0x06001420 RID: 5152 RVA: 0x0006DB86 File Offset: 0x0006BD86
	protected override void OnDisposed()
	{
		if (this.IsInitialized)
		{
			SteamAPI.Shutdown();
		}
		this.m_SteamAPIWarningMessageHook = null;
		base.OnDisposed();
	}

	// Token: 0x040012D9 RID: 4825
	private static bool s_EverInialized;

	// Token: 0x040012DB RID: 4827
	private SteamAPIWarningMessageHook_t m_SteamAPIWarningMessageHook;
}
