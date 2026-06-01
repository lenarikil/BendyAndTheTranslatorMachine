using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000106 RID: 262
public class CH5OpeningScenes : TMGMonoBehaviour
{
	// Token: 0x14000046 RID: 70
	// (add) Token: 0x06000C77 RID: 3191 RVA: 0x0004EA28 File Offset: 0x0004CC28
	// (remove) Token: 0x06000C78 RID: 3192 RVA: 0x0004EA60 File Offset: 0x0004CC60
	public event EventHandler Scene01OnComplete;

	// Token: 0x14000047 RID: 71
	// (add) Token: 0x06000C79 RID: 3193 RVA: 0x0004EA98 File Offset: 0x0004CC98
	// (remove) Token: 0x06000C7A RID: 3194 RVA: 0x0004EAD0 File Offset: 0x0004CCD0
	public event EventHandler Scene02OnComplete;

	// Token: 0x14000048 RID: 72
	// (add) Token: 0x06000C7B RID: 3195 RVA: 0x0004EB08 File Offset: 0x0004CD08
	// (remove) Token: 0x06000C7C RID: 3196 RVA: 0x0004EB40 File Offset: 0x0004CD40
	public event EventHandler Scene03OnComplete;

	// Token: 0x14000049 RID: 73
	// (add) Token: 0x06000C7D RID: 3197 RVA: 0x0004EB78 File Offset: 0x0004CD78
	// (remove) Token: 0x06000C7E RID: 3198 RVA: 0x0004EBB0 File Offset: 0x0004CDB0
	public event EventHandler Scene04OnComplete;

	// Token: 0x1400004A RID: 74
	// (add) Token: 0x06000C7F RID: 3199 RVA: 0x0004EBE8 File Offset: 0x0004CDE8
	// (remove) Token: 0x06000C80 RID: 3200 RVA: 0x0004EC20 File Offset: 0x0004CE20
	public event EventHandler Scene05OnComplete;

	// Token: 0x1400004B RID: 75
	// (add) Token: 0x06000C81 RID: 3201 RVA: 0x0004EC58 File Offset: 0x0004CE58
	// (remove) Token: 0x06000C82 RID: 3202 RVA: 0x0004EC90 File Offset: 0x0004CE90
	public event EventHandler Scene06OnComplete;

	// Token: 0x1400004C RID: 76
	// (add) Token: 0x06000C83 RID: 3203 RVA: 0x0004ECC8 File Offset: 0x0004CEC8
	// (remove) Token: 0x06000C84 RID: 3204 RVA: 0x0004ED00 File Offset: 0x0004CF00
	public event EventHandler Scene07OnComplete;

	// Token: 0x1400004D RID: 77
	// (add) Token: 0x06000C85 RID: 3205 RVA: 0x0004ED38 File Offset: 0x0004CF38
	// (remove) Token: 0x06000C86 RID: 3206 RVA: 0x0004ED70 File Offset: 0x0004CF70
	public event EventHandler Scene01Event01;

	// Token: 0x1400004E RID: 78
	// (add) Token: 0x06000C87 RID: 3207 RVA: 0x0004EDA8 File Offset: 0x0004CFA8
	// (remove) Token: 0x06000C88 RID: 3208 RVA: 0x0004EDE0 File Offset: 0x0004CFE0
	public event EventHandler Scene02Event01;

	// Token: 0x1400004F RID: 79
	// (add) Token: 0x06000C89 RID: 3209 RVA: 0x0004EE18 File Offset: 0x0004D018
	// (remove) Token: 0x06000C8A RID: 3210 RVA: 0x0004EE50 File Offset: 0x0004D050
	public event EventHandler Scene03Event01;

	// Token: 0x14000050 RID: 80
	// (add) Token: 0x06000C8B RID: 3211 RVA: 0x0004EE88 File Offset: 0x0004D088
	// (remove) Token: 0x06000C8C RID: 3212 RVA: 0x0004EEC0 File Offset: 0x0004D0C0
	public event EventHandler Scene05Event01;

	// Token: 0x14000051 RID: 81
	// (add) Token: 0x06000C8D RID: 3213 RVA: 0x0004EEF8 File Offset: 0x0004D0F8
	// (remove) Token: 0x06000C8E RID: 3214 RVA: 0x0004EF30 File Offset: 0x0004D130
	public event EventHandler Scene05Event02;

	// Token: 0x14000052 RID: 82
	// (add) Token: 0x06000C8F RID: 3215 RVA: 0x0004EF68 File Offset: 0x0004D168
	// (remove) Token: 0x06000C90 RID: 3216 RVA: 0x0004EFA0 File Offset: 0x0004D1A0
	public event EventHandler Scene05Event03;

	// Token: 0x14000053 RID: 83
	// (add) Token: 0x06000C91 RID: 3217 RVA: 0x0004EFD8 File Offset: 0x0004D1D8
	// (remove) Token: 0x06000C92 RID: 3218 RVA: 0x0004F010 File Offset: 0x0004D210
	public event EventHandler Scene05Event04;

	// Token: 0x14000054 RID: 84
	// (add) Token: 0x06000C93 RID: 3219 RVA: 0x0004F048 File Offset: 0x0004D248
	// (remove) Token: 0x06000C94 RID: 3220 RVA: 0x0004F080 File Offset: 0x0004D280
	public event EventHandler Scene05Event05;

	// Token: 0x14000055 RID: 85
	// (add) Token: 0x06000C95 RID: 3221 RVA: 0x0004F0B8 File Offset: 0x0004D2B8
	// (remove) Token: 0x06000C96 RID: 3222 RVA: 0x0004F0F0 File Offset: 0x0004D2F0
	public event EventHandler Scene06Event01;

	// Token: 0x06000C97 RID: 3223 RVA: 0x0004F128 File Offset: 0x0004D328
	public override void InitOnComplete()
	{
		AnimationEventUtil.AddAnimationEvent(ref this.m_Tom_Animator, this.m_Tom_Scene_02.name, "CloseDoor", 497);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Tom_Animator, this.m_Tom_Scene_04.name, "TossSoupBowl", 552);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Tom_Animator, this.m_Tom_Scene_04.name, "CloseDoor", 873);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Tom_Animator, this.m_Tom_Scene_07.name, "OpenDoor", 705);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Allison_Animator, this.m_Allison_Scene_05.name, "DisableBrush", 1246);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Allison_Animator, this.m_Allison_Scene_05.name, "EnableSeeingTool", 1395);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Allison_Animator, this.m_Allison_Scene_05.name, "DropSeeingTool", 2033);
		AnimationEventUtil.AddAnimationEvent(ref this.m_Allison_Animator, this.m_Allison_Scene_05.name, "EnableBrush", 3462);
		this.m_Scene1Clips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Opening/Scene1");
		this.m_Scene2Clips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Opening/Scene2");
		this.m_Scene4Clips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Opening/Scene4");
		this.m_Scene5Clips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Opening/Scene5");
		this.m_Scene6Clips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Opening/Scene6");
		this.m_Scene7Clips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Opening/Scene7");
		this.m_PaintBrush.SetActive(false);
		this.m_SeeingTool.gameObject.SetActive(false);
		this.DisableAll();
		base.InitOnComplete();
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x0004F2DC File Offset: 0x0004D4DC
	public void ForceComplete()
	{
		this.m_SafehouseDoor.ForceOpen();
		this.m_Tom.SetActive(false);
		this.m_Allison.SetActive(false);
		for (int i = 0; i < this.m_ObjectsScene07.Length; i++)
		{
			this.m_ObjectsScene07[i].SetActive(true);
		}
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0004F32D File Offset: 0x0004D52D
	public void TossSoupBowl()
	{
		this.m_SoupBowl.AddForce();
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0004F33A File Offset: 0x0004D53A
	public void OpenDoor()
	{
		this.m_SafehouseDoor.OpenDoor();
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0004F347 File Offset: 0x0004D547
	public void CloseDoor()
	{
		this.m_SafehouseDoor.CloseDoor();
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0004F354 File Offset: 0x0004D554
	public void DisableBrush()
	{
		this.m_PaintBrush.SetActive(false);
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0004F362 File Offset: 0x0004D562
	public void EnableBrush()
	{
		this.m_PaintBrush.SetActive(true);
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x0004F370 File Offset: 0x0004D570
	public void EnableSeeingTool()
	{
		this.m_SeeingTool.gameObject.SetActive(true);
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x0004F384 File Offset: 0x0004D584
	public void DropSeeingTool()
	{
		this.m_SeeingTool.SetParent(null);
		Vector3 vector = this.m_SeeingTool.position + Vector3.right * 5f;
		this.m_SeeingTool.DOMove(vector, 0.5f, false).SetEase(Ease.InQuad).SetDelay(1f)
			.OnComplete(delegate
			{
				this.m_SeeingTool.gameObject.SetActive(false);
			});
	}

	// Token: 0x06000CA0 RID: 3232 RVA: 0x0004F3F4 File Offset: 0x0004D5F4
	public void ActivateScene01()
	{
		this.Scene01SetActive(true);
		this.m_SafehouseDoor.ForceClose();
		this.m_Tom.SetActive(false);
		this.m_Allison.SetActive(true);
		this.m_Allison_Animator.Play(this.m_Allison_Scene_01.name);
		for (int i = 0; i < this.m_Scene1Clips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Scene1Clips[i], SubtitleConstants.DIA_CH5_OPENING_SCENE_01[i], false));
			if (i == this.m_Scene1Clips.Length - 2)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene01Event01.Send(this);
				};
			}
		}
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(this.m_Allison_Scene_01.length, new TweenCallback(this.SendScene01OnComplete));
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x0004F4C0 File Offset: 0x0004D6C0
	private void SendScene01OnComplete()
	{
		this.Scene01OnComplete.Send(this);
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x0004F4D0 File Offset: 0x0004D6D0
	public void ActivateScene02()
	{
		this.DisableAll();
		this.Scene02SetActive(true);
		this.m_SafehouseDoor.ForceOpen();
		this.m_Tom.SetActive(true);
		this.m_Allison.SetActive(true);
		this.m_Allison_Animator.Play(this.m_Allison_Scene_02.name);
		this.m_Tom_Animator.Play(this.m_Tom_Scene_02.name);
		for (int i = 0; i < this.m_Scene2Clips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Scene2Clips[i], SubtitleConstants.DIA_CH5_OPENING_SCENE_02[i], false));
			if (i == this.m_Scene2Clips.Length - 2)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene02Event01.Send(this);
				};
			}
		}
		float num = this.m_Allison_Scene_02.length;
		if (this.m_Tom_Scene_02.length > num)
		{
			num = this.m_Tom_Scene_02.length;
		}
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(num, new TweenCallback(this.SendScene02OnComplete));
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x0004F5D4 File Offset: 0x0004D7D4
	private void SendScene02OnComplete()
	{
		this.Scene02OnComplete.Send(this);
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0004F5E4 File Offset: 0x0004D7E4
	public void ActivateScene03()
	{
		this.DisableAll();
		this.Scene03SetActive(true);
		this.m_SafehouseDoor.ForceClose();
		this.m_Tom.SetActive(true);
		this.m_Allison.SetActive(false);
		this.m_Tom_Animator.Play(this.m_Tom_Scene_03.name);
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(this.m_Tom_Scene_03.length * 3f, delegate
		{
			this.Scene03Event01.Send(this);
		});
		this.ClearCallbackSequenceSecondary();
		this.m_CallbackSequenceSecondary = DOTween.Sequence().InsertCallback(this.m_Tom_Scene_03.length * 4f, new TweenCallback(this.SendScene03OnComplete));
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x0004F69D File Offset: 0x0004D89D
	private void SendScene03OnComplete()
	{
		this.Scene03OnComplete.Send(this);
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x0004F6AC File Offset: 0x0004D8AC
	public void ActivateScene04()
	{
		this.DisableAll();
		this.Scene04SetActive(true);
		this.m_SafehouseDoor.ForceOpen();
		this.m_Tom.SetActive(true);
		this.m_Allison.SetActive(true);
		this.m_Allison_Animator.Play(this.m_Allison_Scene_04.name);
		this.m_Tom_Animator.Play(this.m_Tom_Scene_04.name);
		for (int i = 0; i < this.m_Scene4Clips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Scene4Clips[i], SubtitleConstants.DIA_CH5_OPENING_SCENE_04[i], false));
		}
		float num = this.m_Allison_Scene_04.length;
		if (this.m_Tom_Scene_04.length > num)
		{
			num = this.m_Tom_Scene_04.length;
		}
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(num, new TweenCallback(this.SendScene04OnComplete));
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x0004F791 File Offset: 0x0004D991
	private void SendScene04OnComplete()
	{
		this.Scene04OnComplete.Send(this);
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x0004F7A0 File Offset: 0x0004D9A0
	public void ActivateScene05()
	{
		this.DisableAll();
		this.Scene05SetActive(true);
		this.m_SafehouseDoor.ForceClose();
		this.m_Tom.SetActive(false);
		this.m_Allison.SetActive(true);
		this.m_Allison_Animator.Play(this.m_Allison_Scene_05.name);
		for (int i = 0; i < this.m_Scene5Clips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Scene5Clips[i], SubtitleConstants.DIA_CH5_OPENING_SCENE_05[i], false));
			if (i == 15)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene05Event01.Send(this);
				};
			}
			else if (i == 22)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene05Event02.Send(this);
				};
			}
			else if (i == 25)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene05Event03.Send(this);
				};
			}
			else if (i == 26)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene05Event04.Send(this);
				};
			}
			else if (i == this.m_Scene5Clips.Length - 1)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene05Event05.Send(this);
				};
			}
		}
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(this.m_Allison_Scene_05.length, new TweenCallback(this.SendScene05OnComplete));
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x0004F8DC File Offset: 0x0004DADC
	private void SendScene05OnComplete()
	{
		this.Scene05OnComplete.Send(this);
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x0004F8EC File Offset: 0x0004DAEC
	public void ActivateScene06()
	{
		this.DisableAll();
		this.Scene06SetActive(true);
		this.m_SafehouseDoor.ForceClose();
		this.m_Tom.SetActive(true);
		this.m_Allison.SetActive(true);
		this.m_Allison_Animator.Play(this.m_Allison_Scene_06.name);
		this.m_Tom_Animator.Play(this.m_Tom_Scene_06.name);
		for (int i = 0; i < this.m_Scene6Clips.Length; i++)
		{
			AudioObject audioObject = GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Scene6Clips[i], SubtitleConstants.DIA_CH5_OPENING_SCENE_06[i], false));
			if (i == this.m_Scene6Clips.Length - 2)
			{
				audioObject.OnComplete += delegate(object sender, EventArgs e)
				{
					this.Scene06Event01.Send(this);
				};
			}
		}
		float num = this.m_Allison_Scene_06.length;
		if (this.m_Tom_Scene_06.length > num)
		{
			num = this.m_Tom_Scene_06.length;
		}
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(num, new TweenCallback(this.SendScene06OnComplete));
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x0004F9F0 File Offset: 0x0004DBF0
	private void SendScene06OnComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_ch5_scene06_complete", 0f);
		this.Scene06OnComplete.Send(this);
	}

	// Token: 0x06000CAC RID: 3244 RVA: 0x0004FA14 File Offset: 0x0004DC14
	public void ActivateScene07()
	{
		this.DisableAll();
		this.Scene07SetActive(true);
		this.m_SafehouseDoor.ForceClose();
		this.m_Tom.SetActive(true);
		this.m_Allison.SetActive(true);
		this.m_Allison_Animator.Play(this.m_Allison_Scene_07.name);
		this.m_Tom_Animator.Play(this.m_Tom_Scene_07.name);
		for (int i = 0; i < this.m_Scene7Clips.Length; i++)
		{
			GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_Scene7Clips[i], SubtitleConstants.DIA_CH5_OPENING_SCENE_07[i], false));
		}
		float num = this.m_Allison_Scene_07.length;
		if (this.m_Tom_Scene_07.length > num)
		{
			num = this.m_Tom_Scene_07.length;
		}
		this.ClearCallbackSequence();
		this.m_CallbackSequence = DOTween.Sequence().InsertCallback(num, new TweenCallback(this.SendScene07OnComplete));
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x0004FAF9 File Offset: 0x0004DCF9
	private void SendScene07OnComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_ch5_scene07_complete", 0f);
		this.Scene07OnComplete.Send(this);
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x0004FB1C File Offset: 0x0004DD1C
	private void Scene01SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene01.Length; i++)
		{
			this.m_ObjectsScene01[i].SetActive(active);
		}
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x0004FB4C File Offset: 0x0004DD4C
	private void Scene02SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene02.Length; i++)
		{
			this.m_ObjectsScene02[i].SetActive(active);
		}
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x0004FB7C File Offset: 0x0004DD7C
	private void Scene03SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene03.Length; i++)
		{
			this.m_ObjectsScene03[i].SetActive(active);
		}
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x0004FBAC File Offset: 0x0004DDAC
	private void Scene04SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene04.Length; i++)
		{
			this.m_ObjectsScene04[i].SetActive(active);
		}
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x0004FBDC File Offset: 0x0004DDDC
	private void Scene05SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene05.Length; i++)
		{
			this.m_ObjectsScene05[i].SetActive(active);
		}
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x0004FC0C File Offset: 0x0004DE0C
	private void Scene06SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene06.Length; i++)
		{
			this.m_ObjectsScene06[i].SetActive(active);
		}
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x0004FC3C File Offset: 0x0004DE3C
	private void Scene07SetActive(bool active)
	{
		for (int i = 0; i < this.m_ObjectsScene07.Length; i++)
		{
			this.m_ObjectsScene07[i].SetActive(active);
		}
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x0004FC6A File Offset: 0x0004DE6A
	private void ClearCallbackSequence()
	{
		if (this.m_CallbackSequence != null)
		{
			this.m_CallbackSequence.Kill(false);
			this.m_CallbackSequence = null;
		}
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x0004FC87 File Offset: 0x0004DE87
	private void ClearCallbackSequenceSecondary()
	{
		if (this.m_CallbackSequenceSecondary != null)
		{
			this.m_CallbackSequenceSecondary.Kill(false);
			this.m_CallbackSequenceSecondary = null;
		}
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x0004FCA4 File Offset: 0x0004DEA4
	private void DisableAll()
	{
		this.Scene01SetActive(false);
		this.Scene02SetActive(false);
		this.Scene03SetActive(false);
		this.Scene04SetActive(false);
		this.Scene05SetActive(false);
		this.Scene06SetActive(false);
		this.Scene07SetActive(false);
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x0004FCD8 File Offset: 0x0004DED8
	public void SkipFinal()
	{
		this.DisableAll();
		this.Scene07SetActive(true);
		this.ClearCallbackSequence();
		this.ClearCallbackSequenceSecondary();
		this.Scene01OnComplete = null;
		this.Scene02OnComplete = null;
		this.Scene03OnComplete = null;
		this.Scene04OnComplete = null;
		this.Scene05OnComplete = null;
		this.Scene06OnComplete = null;
		this.Scene07OnComplete = null;
		this.Scene01Event01 = null;
		this.Scene02Event01 = null;
		this.Scene03Event01 = null;
		this.Scene05Event01 = null;
		this.Scene05Event02 = null;
		this.Scene05Event03 = null;
		this.Scene05Event04 = null;
		this.Scene05Event05 = null;
		this.Scene06Event01 = null;
		this.m_SafehouseDoor.ForceOpen();
		Object.Destroy(this.m_Allison);
		Object.Destroy(this.m_Tom);
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x0004FD90 File Offset: 0x0004DF90
	protected override void OnDisposed()
	{
		this.ClearCallbackSequence();
		this.ClearCallbackSequenceSecondary();
		this.Scene01OnComplete = null;
		this.Scene02OnComplete = null;
		this.Scene03OnComplete = null;
		this.Scene04OnComplete = null;
		this.Scene05OnComplete = null;
		this.Scene06OnComplete = null;
		this.Scene07OnComplete = null;
		this.Scene01Event01 = null;
		this.Scene02Event01 = null;
		this.Scene03Event01 = null;
		this.Scene05Event01 = null;
		this.Scene05Event02 = null;
		this.Scene05Event03 = null;
		this.Scene05Event04 = null;
		this.Scene05Event05 = null;
		this.Scene06Event01 = null;
		Object.Destroy(this.m_Allison);
		Object.Destroy(this.m_Tom);
		this.m_Allison = null;
		this.m_Allison_Animator = null;
		this.m_Allison_Scene_01 = null;
		this.m_Allison_Scene_02 = null;
		this.m_Allison_Scene_04 = null;
		this.m_Allison_Scene_05 = null;
		this.m_Allison_Scene_06 = null;
		this.m_Allison_Scene_07 = null;
		this.m_Tom = null;
		this.m_Tom_Animator = null;
		this.m_Tom_Scene_02 = null;
		this.m_Tom_Scene_03 = null;
		this.m_Tom_Scene_04 = null;
		this.m_Tom_Scene_06 = null;
		this.m_Tom_Scene_07 = null;
		this.m_ObjectsScene01 = null;
		this.m_ObjectsScene02 = null;
		this.m_ObjectsScene03 = null;
		this.m_ObjectsScene04 = null;
		this.m_ObjectsScene05 = null;
		this.m_ObjectsScene06 = null;
		this.m_ObjectsScene07 = null;
		this.m_SafehouseDoor = null;
		this.m_SoupBowl = null;
		this.m_PaintBrush = null;
		this.m_SeeingTool = null;
		base.OnDisposed();
	}

	// Token: 0x04000B2B RID: 2859
	[Header("Allison")]
	[SerializeField]
	private GameObject m_Allison;

	// Token: 0x04000B2C RID: 2860
	[SerializeField]
	private Animator m_Allison_Animator;

	// Token: 0x04000B2D RID: 2861
	[SerializeField]
	private AnimationClip m_Allison_Scene_01;

	// Token: 0x04000B2E RID: 2862
	[SerializeField]
	private AnimationClip m_Allison_Scene_02;

	// Token: 0x04000B2F RID: 2863
	[SerializeField]
	private AnimationClip m_Allison_Scene_04;

	// Token: 0x04000B30 RID: 2864
	[SerializeField]
	private AnimationClip m_Allison_Scene_05;

	// Token: 0x04000B31 RID: 2865
	[SerializeField]
	private AnimationClip m_Allison_Scene_06;

	// Token: 0x04000B32 RID: 2866
	[SerializeField]
	private AnimationClip m_Allison_Scene_07;

	// Token: 0x04000B33 RID: 2867
	[Header("Tom")]
	[SerializeField]
	private GameObject m_Tom;

	// Token: 0x04000B34 RID: 2868
	[SerializeField]
	private Animator m_Tom_Animator;

	// Token: 0x04000B35 RID: 2869
	[SerializeField]
	private AnimationClip m_Tom_Scene_02;

	// Token: 0x04000B36 RID: 2870
	[SerializeField]
	private AnimationClip m_Tom_Scene_03;

	// Token: 0x04000B37 RID: 2871
	[SerializeField]
	private AnimationClip m_Tom_Scene_04;

	// Token: 0x04000B38 RID: 2872
	[SerializeField]
	private AnimationClip m_Tom_Scene_06;

	// Token: 0x04000B39 RID: 2873
	[SerializeField]
	private AnimationClip m_Tom_Scene_07;

	// Token: 0x04000B3A RID: 2874
	[Header("Objects")]
	[SerializeField]
	private GameObject[] m_ObjectsScene01;

	// Token: 0x04000B3B RID: 2875
	[SerializeField]
	private GameObject[] m_ObjectsScene02;

	// Token: 0x04000B3C RID: 2876
	[SerializeField]
	private GameObject[] m_ObjectsScene03;

	// Token: 0x04000B3D RID: 2877
	[SerializeField]
	private GameObject[] m_ObjectsScene04;

	// Token: 0x04000B3E RID: 2878
	[SerializeField]
	private GameObject[] m_ObjectsScene05;

	// Token: 0x04000B3F RID: 2879
	[SerializeField]
	private GameObject[] m_ObjectsScene06;

	// Token: 0x04000B40 RID: 2880
	[SerializeField]
	private GameObject[] m_ObjectsScene07;

	// Token: 0x04000B41 RID: 2881
	[Header("Other")]
	[SerializeField]
	private CH5SafehouseDoor m_SafehouseDoor;

	// Token: 0x04000B42 RID: 2882
	[SerializeField]
	private CH5SoupBowl m_SoupBowl;

	// Token: 0x04000B43 RID: 2883
	[SerializeField]
	private GameObject m_PaintBrush;

	// Token: 0x04000B44 RID: 2884
	[SerializeField]
	private Transform m_SeeingTool;

	// Token: 0x04000B45 RID: 2885
	private AudioClip[] m_Scene1Clips;

	// Token: 0x04000B46 RID: 2886
	private AudioClip[] m_Scene2Clips;

	// Token: 0x04000B47 RID: 2887
	private AudioClip[] m_Scene4Clips;

	// Token: 0x04000B48 RID: 2888
	private AudioClip[] m_Scene5Clips;

	// Token: 0x04000B49 RID: 2889
	private AudioClip[] m_Scene6Clips;

	// Token: 0x04000B4A RID: 2890
	private AudioClip[] m_Scene7Clips;

	// Token: 0x04000B4B RID: 2891
	private Sequence m_CallbackSequence;

	// Token: 0x04000B4C RID: 2892
	private Sequence m_CallbackSequenceSecondary;
}
