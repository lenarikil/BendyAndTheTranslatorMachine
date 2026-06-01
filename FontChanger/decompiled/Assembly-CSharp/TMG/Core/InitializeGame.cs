using System;
using DG.Tweening;
using InControl;
using S13Audio;
using TMG.Data;
using TMG.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TMG.Core
{
	// Token: 0x020002D0 RID: 720
	public class InitializeGame : TMGMonoBehaviour
	{
		// Token: 0x06001F53 RID: 8019 RVA: 0x000B2214 File Offset: 0x000B0414
		public override void Init()
		{
			base.Init();
			Application.targetFrameRate = 60;
			this.m_GameManager = GameManager.Instance;
			if (this.m_GameManager.isGameLoaded)
			{
				this.InitializeFramework();
				return;
			}
			this.PreloadFramework();
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x000B2248 File Offset: 0x000B0448
		private void PreloadFramework()
		{
			this.InitAssetManager();
			this.InitUIManager();
			this.InitAudioManager();
			this.InitDOTween();
			this.InitPlayerSettings();
			GameManager.Instance.AssetManager.CreateAsset<IntroController>("UI/Intro/MeatlyLogo").OnCompleteEvent += this.HandleSplashScreenOnComplete;
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000B2298 File Offset: 0x000B0498
		private void HandleSplashScreenOnComplete(object sender, EventArgs e)
		{
			IntroController introController = sender as IntroController;
			introController.OnCompleteEvent -= this.HandleSplashScreenOnComplete;
			introController.Dispose();
			GameManager.Instance.UIManager.Show<PreLoaderController>("UI/Loaders/PreLoaderController", "VIEW", null).OnPlayOutComplete += this.HandlePreLoaderOnComplete;
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000B22ED File Offset: 0x000B04ED
		private void HandlePreLoaderOnComplete(object sender, EventArgs e)
		{
			(sender as PreLoaderController).OnPlayOutComplete -= this.HandlePreLoaderOnComplete;
			this.FinalizeFramework();
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x000B230C File Offset: 0x000B050C
		private void InitializeFramework()
		{
			this.InitAssetManager();
			this.InitUIManager();
			this.InitAudioManager();
			this.InitDOTween();
			this.InitPlayerSettings();
			this.InitSaveData();
			this.FinalizeFramework();
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x000B2338 File Offset: 0x000B0538
		private void FinalizeFramework()
		{
			this.InitCharacterManager();
			this.InitParticleManager();
			this.InitPoolingManager();
			this.InitAchievementManager();
			this.InitInControl();
			this.LoadTitleScreen();
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x000B235E File Offset: 0x000B055E
		private void LoadTitleScreen()
		{
			SceneManager.LoadScene("Empty");
			GameManager.Instance.UIManager.Show<TitleScreenController>("UI/Views/TitleScreen", "VIEW", null);
			this.m_GameManager.isGameLoaded = true;
			base.Dispose();
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x000B2397 File Offset: 0x000B0597
		private void InitSaveData()
		{
			if (this.m_GameManager.GameDataManager != null)
			{
				Debug.LogWarning("Game Data Manager already exists.", this);
				return;
			}
			this.m_GameManager.GameDataManager = new GameDataManager();
			this.m_GameManager.GameDataManager.Load();
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x000B23D2 File Offset: 0x000B05D2
		private void InitAssetManager()
		{
			if (this.m_GameManager.AssetManager != null)
			{
				Debug.LogWarning("Asset Manager already exists.", this);
				return;
			}
			this.m_GameManager.AssetManager = new AssetManager();
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000B2400 File Offset: 0x000B0600
		private void InitPoolingManager()
		{
			if (this.m_GameManager.PoolingManager)
			{
				Debug.LogWarning("Pooling Manager already exists.", this);
				return;
			}
			this.m_GameManager.PoolingManager = new GameObject("[POOLING MANAGER]").AddComponent<PoolingManager>();
			Object.DontDestroyOnLoad(this.m_GameManager.PoolingManager.gameObject);
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x000B245A File Offset: 0x000B065A
		private void InitPlayerSettings()
		{
			if (this.m_GameManager.PlayerSettings != null)
			{
				Debug.LogWarning("Player Settings already exists.", this);
				return;
			}
			this.m_GameManager.PlayerSettings = new PlayerSettings();
			this.m_GameManager.PlayerSettings.Initialize();
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x000B2498 File Offset: 0x000B0698
		private void InitAchievementManager()
		{
			this.m_GameManager.SteamManager = Object.FindObjectOfType<SteamManager>();
			if (this.m_GameManager.SteamManager == null)
			{
				this.m_GameManager.SteamManager = new GameObject("[SteamManager]").AddComponent<SteamManager>();
			}
			this.m_GameManager.AchievementManager = new AchievementManager();
			this.m_GameManager.AchievementManager.Init();
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x000B2504 File Offset: 0x000B0704
		private void InitDOTween()
		{
			DOTween.Init(null, null, null);
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x000B2532 File Offset: 0x000B0732
		private void InitInControl()
		{
			InControlManager instance = SingletonMonoBehavior<InControlManager>.Instance;
			instance.enabled = false;
			instance.dontDestroyOnLoad = true;
			instance.enabled = true;
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000B2550 File Offset: 0x000B0750
		private void InitAudioManager()
		{
			if (this.m_GameManager.AudioManager)
			{
				Debug.LogWarning("Audio Manager already exists.", this);
				return;
			}
			this.m_GameManager.AudioManager = AudioManager.Create();
			this.m_GameManager.AssetManager.CreateAsset<S13AudioManager>("S13AudioManager");
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000B25A1 File Offset: 0x000B07A1
		private void InitUIManager()
		{
			if (this.m_GameManager.UIManager)
			{
				Debug.LogWarning("UI Mananger already exists.", this);
				return;
			}
			this.m_GameManager.UIManager = UIManager.Create(null);
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x000B25D2 File Offset: 0x000B07D2
		private void InitCharacterManager()
		{
			if (this.m_GameManager.CharacterManager != null)
			{
				Debug.LogWarning("Character Manager already exists.", this);
				return;
			}
			this.m_GameManager.CharacterManager = new CharacterManager();
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x000B25FD File Offset: 0x000B07FD
		private void InitParticleManager()
		{
			if (this.m_GameManager.ParticleManager != null)
			{
				Debug.LogWarning("Particle Manager already exists.", this);
				return;
			}
			this.m_GameManager.ParticleManager = new ParticleManager();
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x000B2628 File Offset: 0x000B0828
		protected override void OnDisposed()
		{
			this.m_GameManager = null;
			base.OnDisposed();
		}

		// Token: 0x04001AAC RID: 6828
		private GameManager m_GameManager;
	}
}
