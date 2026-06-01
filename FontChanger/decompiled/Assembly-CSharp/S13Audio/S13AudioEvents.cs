using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000258 RID: 600
	public class S13AudioEvents : MonoBehaviour
	{
		// Token: 0x060018DA RID: 6362 RVA: 0x00082564 File Offset: 0x00080764
		private void Start()
		{
			if (this.am == null)
			{
				this.am = Object.FindObjectOfType<S13AudioManager>();
				if (this.am == null)
				{
					Debug.LogError(base.name + ": S13AudioManager not found in scene.", base.gameObject);
				}
			}
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x000825B4 File Offset: 0x000807B4
		private void evt_game_is_awake()
		{
			GameManager.Instance.AudioManager.AudioMixer.SetFloat("Master", 0f);
			GameManager.Instance.AudioManager.AudioMixer.SetFloat("Dialogue", 0f);
			GameManager.Instance.AudioManager.AudioMixer.SetFloat("Music", 0f);
			GameManager.Instance.AudioManager.AudioMixer.SetFloat("Effects", 0f);
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x0008263D File Offset: 0x0008083D
		private void evt_game_at_main_menu()
		{
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0f);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 0f);
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x00082674 File Offset: 0x00080874
		private void evt_game_at_loading_chapter1()
		{
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", -80f, 0f, true);
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", 3f, 6f, true);
			this.am.UnloadAllSoundBanks();
			this.am.LoadSoundBank("CH1 Soundbank");
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x000826DC File Offset: 0x000808DC
		private void evt_game_at_loading_chapter2()
		{
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", -80f, 0f, true);
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", 3f, 6f, true);
			this.am.UnloadAllSoundBanks();
			this.am.LoadSoundBank("CH2 Soundbank");
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x00082744 File Offset: 0x00080944
		private void evt_game_at_loading_chapter3()
		{
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", -80f, 0f, true);
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", 3f, 6f, true);
			this.am.UnloadAllSoundBanks();
			this.am.LoadSoundBank("CH3 Soundbank");
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x000827AC File Offset: 0x000809AC
		private void evt_game_at_loading_chapter4()
		{
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", -80f, 0f, true);
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", 3f, 6f, true);
			this.am.UnloadAllSoundBanks();
			this.am.LoadSoundBank("CH4 Soundbank");
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00082814 File Offset: 0x00080A14
		private void evt_game_at_loading_chapter5()
		{
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", -80f, 0f, true);
			this.am.LerpMixerProperty("S13BaseMixer", "S13MasterVolume", 3f, 6f, true);
			this.am.UnloadAllSoundBanks();
			this.am.LoadSoundBank("CH5 Soundbank");
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x0008287C File Offset: 0x00080A7C
		private void evt_game_at_chapter_titles()
		{
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x0008287E File Offset: 0x00080A7E
		private void evt_game_at_gameplay()
		{
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00082880 File Offset: 0x00080A80
		private void evt_game_at_new_objective()
		{
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00082882 File Offset: 0x00080A82
		private void evt_game_at_paused()
		{
			this.am.SetMixerProperty("S13BaseMixer", "S13MasterVolume", -80f);
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x0008289E File Offset: 0x00080A9E
		private void evt_game_at_resume()
		{
			this.am.SetMixerProperty("S13BaseMixer", "S13MasterVolume", 3f);
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x000828BA File Offset: 0x00080ABA
		private void evt_game_at_quit_prompt()
		{
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000828BC File Offset: 0x00080ABC
		private void evt_save_punchin()
		{
			this.am.PlayAudio("vo_henry_save");
			this.am.PlayAudio("sfx_save_bell");
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000828E0 File Offset: 0x00080AE0
		private void evt_deathtunnel_start()
		{
			this.am.ToSnapshot("TMGAudioMixer", "mxs_death_tunnel", 0.5f);
			this.am.PlayAudio("sfx_death_tunnel_start_ink");
			this.am.PlayAudio("sfx_death_tunnel_start_lfe");
			this.am.PlayAudio("sfx_death_tunnel_loop");
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x00082937 File Offset: 0x00080B37
		private void evt_deathtunnel_stop()
		{
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 2f);
			this.am.StopAudio("sfx_death_tunnel_loop", false);
			this.am.PlayAudio("sfx_death_tunnel_stop");
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00082974 File Offset: 0x00080B74
		private void evt_horror_vision_start()
		{
			this.am.PlayAudio("sfx_horror_vision_start");
			this.am.PlayAudio("sfx_horror_vision_loop");
			this.am.PlayAudio("sfx_horror_voices_loop");
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x000829A8 File Offset: 0x00080BA8
		private void evt_horror_vision_stop()
		{
			this.am.StopAudio("sfx_horror_vision_start", false);
			this.am.StopAudio("sfx_horror_vision_loop", false);
			this.am.StopAudio("sfx_horror_voices_loop", false);
			this.am.PlayAudio("sfx_horror_vision_stop");
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x000829F8 File Offset: 0x00080BF8
		private void evt_miracle_station_enter()
		{
			this.am.ToSnapshot("S13BaseMixer", "mxs_CH0_inside_LMS", 2f);
			this.am.PlayAudio("sfx_lms_enter");
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x00082A24 File Offset: 0x00080C24
		private void evt_miracle_station_exit()
		{
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 1f);
			this.am.PlayAudio("sfx_lms_exit");
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x00082A50 File Offset: 0x00080C50
		private void evt_valve_drains_ink()
		{
			this.am.PlayAudio("sfx_ink_valve_drain");
			this.am.PlayAudio("sfx_ink_vavle_blubs");
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x00082A72 File Offset: 0x00080C72
		private void evt_player_dead()
		{
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x00082A74 File Offset: 0x00080C74
		private void evt_player_respawned()
		{
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x00082A76 File Offset: 0x00080C76
		private void evt_screen_shake_start()
		{
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x00082A78 File Offset: 0x00080C78
		private void evt_screen_shake_stop()
		{
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x00082A7A File Offset: 0x00080C7A
		private void evt_ink_machine_passby_start()
		{
			this.am.PlayAudio("sfx_ink_machine_passby_loop", 3f);
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x00082A91 File Offset: 0x00080C91
		private void evt_seeing_tool_on()
		{
			this.am.PlayAudio("sfx_seeing_tool_on");
			this.am.PlayAudio("sfx_seeing_tool_loop");
		}

		// Token: 0x060018F6 RID: 6390 RVA: 0x00082AB3 File Offset: 0x00080CB3
		private void evt_seeing_tool_off()
		{
			this.am.StopAudio("sfx_seeing_tool_on", false);
			this.am.StopAudio("sfx_seeing_tool_loop", false);
			this.am.PlayAudio("sfx_seeing_tool_off");
		}

		// Token: 0x060018F7 RID: 6391 RVA: 0x00082AE7 File Offset: 0x00080CE7
		private void evt_new_test()
		{
		}

		// Token: 0x060018F8 RID: 6392 RVA: 0x00082AE9 File Offset: 0x00080CE9
		private void evt_battery_pack_on()
		{
			this.am.PlayAudio("sfx_battery_start");
			this.am.PlayAudio("sfx_battery_loop");
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x00082B0C File Offset: 0x00080D0C
		private void evt_ink_machine_reveal_start()
		{
			this.am.PlayAudio("sfx_ink_machine_unlock");
			this.am.PlayAudio("sfx_ink_machine_moving_chains", 13f);
			this.am.PlayAudioDelayed("sfx_ink_machine_moving_loop", 6f);
			this.am.StopAudioDelayed("sfx_ink_machine_moving_loop", 19f, false);
			this.am.PlayAudioDelayed("sfx_ink_machine_stop", 19f);
			this.am.PlayAudio("amb_3gears_metal_barn");
			this.am.PlayAudio("amb_3gears_loop_barn");
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x00082B9E File Offset: 0x00080D9E
		private void evt_ink_machine_reveal_stop()
		{
			this.am.PlayAudio("amb_cage_idle_moves_left");
			this.am.PlayAudio("amb_cage_idle_moves_room");
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x00082BC0 File Offset: 0x00080DC0
		private void evt_ink_pressure_restored()
		{
			this.oc.Play("InkPipes");
			this.am.PlayAudio("sfx_ink_heavy_flow_loop");
			this.am.PlayAudio("amb_tile_wall_mech_theatre");
			this.am.PlayAudio("sfx_ink_pipe_burst");
			this.am.PlayAudio("sfx_ink_pipe_flow");
			this.am.PlayAudio("sfx_ink_floor");
			this.am.PlayAudio("amb_tile_wall_mech_power1");
			this.am.PlayAudio("amb_tile_wall_mech_power2");
			this.oc.Stop("Theatre");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.ToSnapshot("PropsStatic", "ink_pumping", 2f);
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x00082C88 File Offset: 0x00080E88
		private void evt_main_power_switch_activated()
		{
			this.am.PlayAudio("sfx_main_power_switched_on");
			this.am.PlayAudioDelayed("sfx_ink_machine_working_loop", 5f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_CH1_main_power", 0f);
			this.am.InvokeEvent("evt_main_power_mix_reset", 6f);
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00082CE9 File Offset: 0x00080EE9
		private void evt_main_power_mix_reset()
		{
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 6f);
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x00082D08 File Offset: 0x00080F08
		private void evt_bendy_appears()
		{
			this.am.PlayAudio("sfx_ink_heavy_everywhere");
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0f);
			this.am.ToSnapshot("PropsStatic", "default", 1f);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_bendy_overload", 4f);
			this.am.ToSnapshot("CH1Defaults", "mxs_running_away", 0f);
			this.oc.Enable("Stairwell");
			this.oc.Enable("Basement");
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x00082DB0 File Offset: 0x00080FB0
		private void evt_floor_caves_in()
		{
			this.am.PlayAudio("sfx_floor_cavein_mix");
			this.am.PlayAudio("sfx_ink_machine_working_finale");
			this.am.StopAudio("sfx_ink_machine_working_loop", false);
			this.am.StopAudio("sfx_ink_heavy_everywhere", false);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 0f);
			this.am.ToSnapshot("CH1Defaults", "mxs_base", 0.5f);
			this.oc.Destroy("MainRoom", true);
			this.oc.Destroy("DreamsHallway", true);
			this.oc.Destroy("LargeHallway", true);
			this.oc.Destroy("BorisRoom", true);
			this.oc.Destroy("PowerRoom", true);
			this.oc.Destroy("Theatre", true);
			this.oc.Destroy("InkBarn", true);
			this.oc.Destroy("ArtRoom", true);
			this.oc.Destroy("ArtBath", true);
			this.oc.Destroy("BreakRoom", true);
			this.oc.Destroy("InkPipes", true);
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x00082EEE File Offset: 0x000810EE
		private void evt_stairwell_valve1()
		{
			this.am.StopAudio("sfx_valve1_ink_flood", false);
			this.am.InvokeEvent("evt_valve_drains_ink", 1f);
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x00082F16 File Offset: 0x00081116
		private void evt_stairwell_valve2()
		{
			this.am.StopAudio("sfx_valve2_ink_flood", false);
			this.am.InvokeEvent("evt_valve_drains_ink", 1f);
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x00082F3E File Offset: 0x0008113E
		private void evt_stairwell_valve3()
		{
			this.am.StopAudio("sfx_valve3_ink_flood", false);
			this.am.InvokeEvent("evt_valve_drains_ink", 1f);
			this.am.StopAudio("sfx_ink_machine_working_finale", false);
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x00082F77 File Offset: 0x00081177
		private void evt_bendy_finale_scare()
		{
			this.am.StopAllAudio(false);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_bendy_overload", 0f);
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x00082FA0 File Offset: 0x000811A0
		private void evt_CH1_save_point_01()
		{
			this.am.PlayAudio("amb_3gears_metal_barn");
			this.am.PlayAudio("amb_3gears_loop_barn");
			this.am.PlayAudio("amb_cage_idle_moves_left");
			this.am.PlayAudio("amb_cage_idle_moves_room");
			this.am.PlayAudio("sfx_battery_loop");
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x00083000 File Offset: 0x00081200
		private void evt_CH1_save_point_03()
		{
			this.evt_CH1_save_point_01();
			this.oc.Stop("Theatre");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.PlayAudio("sfx_ink_heavy_flow_loop");
			this.am.PlayAudio("amb_tile_wall_mech_theatre");
			this.am.PlayAudio("sfx_ink_floor");
			this.am.PlayAudio("amb_tile_wall_mech_power1");
			this.am.PlayAudio("amb_tile_wall_mech_power2");
			this.am.ToSnapshot("PropsStatic", "ink_pumping", 2f);
			this.oc.Play("InkPipes");
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000830AE File Offset: 0x000812AE
		private void evt_CH1_save_point_04()
		{
			this.evt_CH1_save_point_03();
			this.am.PlayAudio("sfx_ink_machine_working_loop");
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000830C8 File Offset: 0x000812C8
		private void evt_CH1_save_point_05()
		{
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0f);
			this.am.ToSnapshot("PropsStatic", "default", 0f);
			this.oc.Destroy("MainRoom", true);
			this.oc.Destroy("DreamsHallway", true);
			this.oc.Destroy("LargeHallway", true);
			this.oc.Destroy("BorisRoom", true);
			this.oc.Destroy("PowerRoom", true);
			this.oc.Destroy("Theatre", true);
			this.oc.Destroy("InkBarn", true);
			this.oc.Destroy("ArtRoom", true);
			this.oc.Destroy("ArtBath", true);
			this.oc.Destroy("BreakRoom", true);
			this.am.PlayAudio("sfx_ink_machine_working_finale");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.StopAudio("sfx_ink_machine_working_loop", false);
			this.am.StopAudio("amb_tile_wall_mech_power1", false);
			this.am.StopAudio("amb_tile_wall_mech_power2", false);
			this.oc.Enable("Stairwell");
			this.oc.Enable("Basement");
			this.oc.Play("Stairwell");
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00083238 File Offset: 0x00081438
		private void evt_CH1_save_point_06()
		{
			this.evt_CH1_save_point_05();
			this.oc.Play("Stairwell");
			this.am.StopAudio("sfx_valve1_ink_flood", false);
			this.am.StopAudio("sfx_valve2_ink_flood", false);
			this.am.StopAudio("sfx_valve3_ink_flood", false);
			this.am.StopAudio("sfx_ink_machine_working_finale", false);
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0008329F File Offset: 0x0008149F
		private void evt_main_room_enter()
		{
			this.oc.Play("MainRoom");
			this.am.PlayAudio("amb_original_horror_loop");
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000832C1 File Offset: 0x000814C1
		private void evt_main_room_exit()
		{
			this.oc.Stop("MainRoom");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000832E4 File Offset: 0x000814E4
		private void evt_dreams_hallway_enter()
		{
			this.oc.Play("DreamsHallway");
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x000832F6 File Offset: 0x000814F6
		private void evt_dreams_hallway_exit()
		{
			this.oc.Stop("DreamsHallway");
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x00083308 File Offset: 0x00081508
		private void evt_large_hallway_enter()
		{
			this.oc.Play("LargeHallway");
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x0008331A File Offset: 0x0008151A
		private void evt_large_hallway_exit()
		{
			this.oc.Stop("LargeHallway");
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0008332C File Offset: 0x0008152C
		private void evt_boris_room_enter()
		{
			this.oc.Play("BorisRoom");
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0008333E File Offset: 0x0008153E
		private void evt_boris_room_exit()
		{
			this.oc.Stop("BorisRoom");
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x00083350 File Offset: 0x00081550
		private void evt_boris_rumbletrap_enter()
		{
			this.am.ToSnapshot("CH1 Ambience by Section", "mxs_boris_rumble", 1f);
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0008336C File Offset: 0x0008156C
		private void evt_boris_rumbletrap_exit()
		{
			this.am.ToSnapshot("CH1 Ambience by Section", "mxs_base", 1f);
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x00083388 File Offset: 0x00081588
		private void evt_power_room_enter()
		{
			this.oc.Play("PowerRoom");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x000833BB File Offset: 0x000815BB
		private void evt_power_room_exit()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.oc.Stop("PowerRoom");
			this.am.StopAudio("amb_industrial_loop", false);
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000833EE File Offset: 0x000815EE
		private void evt_theatre_enter()
		{
			this.oc.Play("Theatre");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x00083421 File Offset: 0x00081621
		private void evt_theatre_exit()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x00083444 File Offset: 0x00081644
		private void evt_theatre_mixtrap_ink_enter()
		{
			this.am.ToSnapshot("CH1ScriptedEvents", "Theatre", 0.5f);
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x00083460 File Offset: 0x00081660
		private void evt_theatre_mixtrap_ink_exit()
		{
			this.am.ToSnapshot("CH1ScriptedEvents", "Base", 4f);
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0008347C File Offset: 0x0008167C
		private void evt_ink_barn_enter()
		{
			this.am.PlayAudio("amb_airy_outdoor");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0008349F File Offset: 0x0008169F
		private void evt_ink_barn_exit()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.StopAudio("amb_airy_outdoor", false);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000834C2 File Offset: 0x000816C2
		private void evt_art_room_enter()
		{
			this.oc.Play("ArtRoom");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000834F5 File Offset: 0x000816F5
		private void evt_art_room_exit()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.oc.Stop("ArtRoom");
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x00083528 File Offset: 0x00081728
		private void evt_art_bath_enter()
		{
			this.oc.Play("ArtBath");
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0008353A File Offset: 0x0008173A
		private void evt_art_bath_exit()
		{
			this.oc.Stop("ArtBath");
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x0008354C File Offset: 0x0008174C
		private void evt_break_room_enter()
		{
			this.oc.Play("BreakRoom");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0008357F File Offset: 0x0008177F
		private void evt_break_room_exit()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.oc.Stop("BreakRoom");
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x000835B2 File Offset: 0x000817B2
		private void evt_stairwell_enter()
		{
			this.oc.Play("Stairwell");
			this.am.PlayAudio("amb_original_bendy_loop");
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x000835D4 File Offset: 0x000817D4
		private void evt_basement_final_enter()
		{
			this.oc.Play("Basement");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.StopAudio("amb_original_bendy_loop", false);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x00083607 File Offset: 0x00081807
		private void evt_basement_final_exit()
		{
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x0008362A File Offset: 0x0008182A
		private void evt_enter_music_department()
		{
			this.am.PlayAudio("sfx_gate_pipe", 4f);
			this.am.PlayAudio("sfx_gate_metal_rolling_open");
			this.am.PlayAudio("sfx_gate_rumble");
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x00083661 File Offset: 0x00081861
		private void evt_ch2_dept_ink_blob_fall()
		{
			this.am.PlayAudio("sfx_ink_blob_fall");
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x00083673 File Offset: 0x00081873
		private void evt_ch2_dept_ink_blob_land()
		{
			this.am.PlayAudio("sfx_ink_blob_land");
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x00083685 File Offset: 0x00081885
		private void evt_office_stairs_ink_drained()
		{
			this.oc.Destroy("OfficeFlood", true);
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x00083698 File Offset: 0x00081898
		private void evt_office_door_ink_drained()
		{
			this.oc.Destroy("OfficeInk", true);
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000836AC File Offset: 0x000818AC
		private void evt_office_lever_thrown()
		{
			this.am.InvokeEvent("evt_valve_drains_ink", 1f);
			this.am.PlayAudio("sfx_pump_control_bangs", 6f);
			this.am.PlayAudio("sfx_pump_control_more", 6f);
			this.am.PlayAudio("sfx_pump_control_switched_on");
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x00083708 File Offset: 0x00081908
		private void evt_sammy_knocks_out_player()
		{
			this.am.PlayAudio("m_sammy_revealed");
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x0008371C File Offset: 0x0008191C
		private void evt_sewer_puzzle_winch_up_start()
		{
			this.am.PlayAudio("sfx_sewer_puzzle_winch_up_start");
			this.am.PlayAudio("sfx_sewer_puzzle_winch_up_start2");
			this.am.PlayAudioDelayed("sfx_sewer_puzzle_winch_up_stop", 7.5f);
			this.am.StopAudioDelayed("sfx_sewer_puzzle_winch_up_start", 8f, false);
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x00083774 File Offset: 0x00081974
		private void evt_sewer_puzzle_winch_down()
		{
			this.am.PlayAudio("sfx_sewer_puzzle_winch_down");
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x00083786 File Offset: 0x00081986
		private void evt_CH2_save_point_01()
		{
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00083788 File Offset: 0x00081988
		private void evt_CH2_save_point_02()
		{
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0008378A File Offset: 0x0008198A
		private void evt_CH2_save_point_03()
		{
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0008378C File Offset: 0x0008198C
		private void evt_CH2_save_point_04()
		{
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0008378E File Offset: 0x0008198E
		private void evt_CH2_save_point_05()
		{
			this.evt_musicdepartment_exit();
			this.evt_sammyoffice_enter_from_dept();
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x0008379C File Offset: 0x0008199C
		private void evt_CH2_save_point_06()
		{
			this.evt_sammyoffice_exit_to_dept();
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000837A4 File Offset: 0x000819A4
		private void evt_CH2_save_point_07()
		{
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x000837A6 File Offset: 0x000819A6
		private void evt_CH2_save_point_08()
		{
			this.evt_sammyoffice_enter_from_dept();
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000837AE File Offset: 0x000819AE
		private void evt_CH2_save_point_09()
		{
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000837B0 File Offset: 0x000819B0
		private void evt_CH2_save_point_10()
		{
			this.evt_office_door_ink_drained();
			this.evt_sewers_exit();
			this.evt_sammyoffice_enter_from_dept();
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x000837C4 File Offset: 0x000819C4
		private void evt_CH2_save_point_11()
		{
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000837C6 File Offset: 0x000819C6
		private void evt_CH2_save_point_12()
		{
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x000837C8 File Offset: 0x000819C8
		private void evt_CH2_save_point_13()
		{
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x000837CA File Offset: 0x000819CA
		private void evt_ch2_opening_enter()
		{
			this.oc.Play("Opening");
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x000837DC File Offset: 0x000819DC
		private void evt_ch2_opening_exit()
		{
			this.oc.Stop("Opening");
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x000837EE File Offset: 0x000819EE
		private void evt_ch2_opening_loops_enter()
		{
			this.am.ToSnapshot("CH2Defaults", "Opening", 0.5f);
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.PlayAudio("amb_closeup_loop");
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0008382A File Offset: 0x00081A2A
		private void evt_ch2_opening_loops_exit()
		{
			this.am.StopAudio("amb_original_bendy_loop", false);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0008383D File Offset: 0x00081A3D
		private void evt_sammyhallway_enter()
		{
			this.oc.Play("SammyHallway");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.ToSnapshot("CH2Defaults", "Opening", 0.5f);
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x00083879 File Offset: 0x00081A79
		private void evt_sammyhallway_exit()
		{
			this.oc.Stop("SammyHallway");
			this.am.StopAudio("amb_original_bendy_loop", false);
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x0008389C File Offset: 0x00081A9C
		private void evt_musicdepartment_enter()
		{
			this.oc.Play("MusicDepartment");
			this.am.PlayAudio("amb_industrial_loop_studio");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.ToSnapshot("CH2Defaults", "MusicDepartment", 2f);
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x000838F3 File Offset: 0x00081AF3
		private void evt_musicdepartment_exit()
		{
			this.oc.Stop("MusicDepartment");
			this.am.StopAudio("amb_industrial_loop_studio", false);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00083916 File Offset: 0x00081B16
		private void evt_music_ink_enter()
		{
			this.am.PlayAudio("amb_water_flooded_loop_stairs");
			this.am.ToSnapshot("CH2 Ambience by Section", "mxs_sammy_ink", 1f);
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00083942 File Offset: 0x00081B42
		private void evt_music_ink_exit()
		{
			this.am.StopAudio("amb_water_flooded_loop_stairs", false);
			this.am.ToSnapshot("CH2 Ambience by Section", "mxs_default", 1f);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x00083970 File Offset: 0x00081B70
		private void evt_recordingstudio_enter()
		{
			this.oc.Play("RecordingStudio");
			this.am.ToSnapshot("CH2Defaults", "RecordingStudio", 2f);
			this.am.ToSnapshot("PropsStatic", "default", 1f);
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x000839C1 File Offset: 0x00081BC1
		private void evt_recordingstudio_exit()
		{
			this.oc.Stop("RecordingStudio");
			this.am.ToSnapshot("CH2Defaults", "MusicDepartment", 2f);
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x000839ED File Offset: 0x00081BED
		private void evt_recordingstudio_balcony_enter()
		{
			this.am.PlayAudio("amb_industrial_loop_balcony");
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x000839FF File Offset: 0x00081BFF
		private void evt_recordingstudio_balcony_exit()
		{
			this.am.StopAudio("amb_industrial_loop_balcony", false);
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00083A14 File Offset: 0x00081C14
		private void evt_secretroom_enter()
		{
			this.oc.Play("SecretRoom");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("PropsStatic", "ink_pumping", 1f);
			this.am.ToSnapshot("CH2Defaults", "SecretSideRoom", 0.1f);
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00083A78 File Offset: 0x00081C78
		private void evt_secretroom_exit()
		{
			this.oc.Stop("SecretRoom");
			this.am.StopAudio("amb_original_bendy_loop", false);
			this.am.ToSnapshot("PropsStatic", "default", 1f);
			this.am.ToSnapshot("CH2Defaults", "RecordingStudio", 0.1f);
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00083ADA File Offset: 0x00081CDA
		private void evt_office_ink_enter()
		{
			this.oc.Play("OfficeFlood");
			this.am.ToSnapshot("CH2 Ambience by Section", "mxs_sammy_ink", 1f);
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00083B06 File Offset: 0x00081D06
		private void evt_office_ink_exit()
		{
			this.oc.Stop("OfficeFlood");
			this.am.ToSnapshot("CH2 Ambience by Section", "mxs_default", 3f);
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00083B34 File Offset: 0x00081D34
		private void evt_sammyoffice_enter_from_dept()
		{
			this.oc.Play("SammyOffice");
			this.oc.Play("OfficeInk");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.ToSnapshot("CH2Defaults", "Office", 2f);
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00083B9C File Offset: 0x00081D9C
		private void evt_sammyoffice_exit_to_dept()
		{
			this.oc.Stop("SammyOffice");
			this.oc.Stop("OfficeInk");
			this.am.StopAudio("amb_original_horror_loop", false);
			this.am.StopAudio("amb_heavy_loop", false);
			this.am.ToSnapshot("CH2Defaults", "MusicDepartment", 2f);
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x00083C08 File Offset: 0x00081E08
		private void evt_sammyoffice_enter_from_infirmary()
		{
			this.oc.Play("SammyOffice");
			this.oc.Play("OfficeInk");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.ToSnapshot("CH2Defaults", "Office", 2f);
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x00083C5F File Offset: 0x00081E5F
		private void evt_sammyoffice_exit_to_infirmary()
		{
			this.oc.Stop("SammyOffice");
			this.oc.Stop("OfficeInk");
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00083C94 File Offset: 0x00081E94
		private void evt_infirmary_enter()
		{
			this.oc.Play("Infirmary");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.ToSnapshot("CH2Defaults", "Infirmary", 3f);
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x00083D0C File Offset: 0x00081F0C
		private void evt_infirmary_exit()
		{
			this.oc.Stop("Infirmary");
			this.am.StopAudio("amb_industrial_loop", false);
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00083D2F File Offset: 0x00081F2F
		private void evt_sewers_enter()
		{
			this.oc.Play("Sewers");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.ToSnapshot("CH2Defaults", "Horror", 3f);
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00083D6B File Offset: 0x00081F6B
		private void evt_sewers_exit()
		{
			this.oc.Stop("Sewers");
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x00083D80 File Offset: 0x00081F80
		private void evt_machineroom_enter()
		{
			this.oc.Play("MachineRoom");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.ToSnapshot("CH2Defaults", "MachineRoom", 1f);
			this.am.ToSnapshot("Sewers", "MachineRoom", 1f);
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x00083DF4 File Offset: 0x00081FF4
		private void evt_machineroom_exit()
		{
			this.oc.Stop("MachineRoom");
			this.am.StopAudio("amb_industrial_loop", false);
			this.am.ToSnapshot("CH2Defaults", "Horror", 3f);
			this.am.ToSnapshot("Sewers", "Base", 1f);
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00083E58 File Offset: 0x00082058
		private void evt_sacrifice_enter()
		{
			this.oc.Play("Sacrifice");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.ToSnapshot("CH2Defaults", "Office", 1f);
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x00083EBF File Offset: 0x000820BF
		private void evt_sacrifice_exit()
		{
			this.oc.Stop("Sacrifice");
			this.am.StopAudio("amb_original_horror_loop", false);
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00083EF3 File Offset: 0x000820F3
		private void evt_bendychase_enter()
		{
			this.oc.Play("BendyChase");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.ToSnapshot("CH2Defaults", "Heavy", 2f);
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00083F2F File Offset: 0x0008212F
		private void evt_bendychase_exit()
		{
			this.oc.Stop("BendyChase");
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x00083F41 File Offset: 0x00082141
		private void evt_borisreveal_enter()
		{
			this.oc.Play("BorisReveal");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.ToSnapshot("CH2Defaults", "Horror", 2f);
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x00083F7D File Offset: 0x0008217D
		private void evt_borisreveal_exit()
		{
			this.oc.Stop("BorisReveal");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x00083FA0 File Offset: 0x000821A0
		private void evt_safehouse_closed()
		{
			this.oc.Destroy("SafeHouse", true);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x00083FB3 File Offset: 0x000821B3
		private void evt_darkhallway_closed()
		{
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x00083FB5 File Offset: 0x000821B5
		private void evt_activate_workshop_mech_right()
		{
			this.oc.Enable("Workshop_Mech_Right");
			this.oc.Play("Workshop_Mech_Right");
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00083FD7 File Offset: 0x000821D7
		private void evt_activate_workshop_mech_left()
		{
			this.oc.Enable("Workshop_Mech_Left");
			this.oc.Play("Workshop_Mech_Left");
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00083FF9 File Offset: 0x000821F9
		private void evt_toys_found1()
		{
			this.am.ToSnapshot("CH3Workshop", "1Active", 2f);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00084015 File Offset: 0x00082215
		private void evt_toys_found2()
		{
			this.am.ToSnapshot("CH3Workshop", "2Active", 2f);
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00084031 File Offset: 0x00082231
		private void evt_toys_found3()
		{
			this.am.ToSnapshot("CH3Workshop", "3Active", 2f);
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0008404D File Offset: 0x0008224D
		private void evt_toys_found4()
		{
			this.am.ToSnapshot("CH3Workshop", "AllActive", 2f);
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00084069 File Offset: 0x00082269
		private void evt_alice_reveal_start()
		{
			this.oc.Stop("AliceReveal");
			this.am.StopAudio("amb_original_bendy_loop", false);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_alice_monologues", 1f);
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x000840A6 File Offset: 0x000822A6
		private void evt_alice_reveal_complete()
		{
			this.oc.Play("AliceReveal");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 1f);
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x000840E2 File Offset: 0x000822E2
		private void evt_elevator_start()
		{
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x000840E4 File Offset: 0x000822E4
		private void evt_elevator_stop()
		{
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x000840E6 File Offset: 0x000822E6
		private void evt_ch3_secret_flood_empty()
		{
			this.oc.Destroy("Level_P_flood", true);
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x000840FC File Offset: 0x000822FC
		private void evt_safehouse_enter()
		{
			this.oc.Play("SafeHouse");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_safehouse", 1f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_tiny", 0.5f);
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0008416D File Offset: 0x0008236D
		private void evt_safehouse_exit()
		{
			this.oc.Stop("SafeHouse");
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00084180 File Offset: 0x00082380
		private void evt_darkhallway_enter()
		{
			this.oc.Play("DarkHallway");
			this.am.ToSnapshot("CH3Defaults", "mxs_darkhallway", 1f);
			this.oc.Enable("HeavenlyToys");
			this.oc.Enable("Workshop");
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x000841D7 File Offset: 0x000823D7
		private void evt_darkhallway_exit()
		{
			this.oc.Stop("DarkHallway");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.StopAudio("amb_heavy_loop", false);
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0008420C File Offset: 0x0008240C
		private void evt_heavenlytoys_enter()
		{
			this.oc.Play("HeavenlyToys");
			this.am.PlayAudio("amb_airy_outdoor");
			this.am.ToSnapshot("CH3Defaults", "mxs_heavenlytoys", 3f);
			this.oc.Destroy("SafeHouse", true);
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x00084264 File Offset: 0x00082464
		private void evt_heavenlytoys_exit()
		{
			this.oc.Stop("HeavenlyToys");
			this.am.StopAudio("amb_airy_outdoor", false);
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x00084287 File Offset: 0x00082487
		private void evt_workshop_enter()
		{
			this.oc.Play("Workshop");
			this.am.ToSnapshot("CH3Defaults", "mxs_workshop", 2f);
			this.oc.Enable("AliceReveal");
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x000842C3 File Offset: 0x000824C3
		private void evt_workshop_exit()
		{
			this.oc.Stop("Workshop");
			this.am.ToSnapshot("CH3Defaults", "mxs_heavenlytoys", 1f);
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x000842F0 File Offset: 0x000824F0
		private void evt_alicereveal_enter()
		{
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_alicereveal", 2f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0.5f);
			this.oc.Enable("ChoicesHallways");
			this.oc.Enable("ChoicesDevil");
			this.oc.Enable("ChoicesAngel");
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x00084371 File Offset: 0x00082571
		private void evt_alicereveal_exit()
		{
			this.am.StopAudio("amb_original_bendy_loop", false);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_corridor", 0.5f);
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x000843A0 File Offset: 0x000825A0
		private void evt_choices_enter()
		{
			this.oc.Play("ChoicesHallways");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_choices", 2.5f);
			this.oc.Enable("LiftHallways");
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x00084407 File Offset: 0x00082607
		private void evt_choices_exit()
		{
			this.oc.Stop("ChoicesHallways");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x0008443B File Offset: 0x0008263B
		private void evt_choices_devil_enter()
		{
			this.oc.Play("ChoicesDevil");
			this.oc.Destroy("ChoicesAngel", true);
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x0008445E File Offset: 0x0008265E
		private void evt_choices_devil_exit()
		{
			this.oc.Stop("ChoicesDevil");
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00084470 File Offset: 0x00082670
		private void evt_choices_angel_enter()
		{
			this.oc.Play("ChoicesAngel");
			this.oc.Destroy("ChoicesDevil", true);
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x00084493 File Offset: 0x00082693
		private void evt_choices_angel_exit()
		{
			this.oc.Stop("ChoicesAngel");
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x000844A8 File Offset: 0x000826A8
		private void evt_from_choices_to_lift()
		{
			this.oc.Stop("ChoicesHallways");
			this.am.StopAudio("amb_closeup_loop", false);
			this.evt_lift_hallways_enter();
			this.oc.Enable("TrailerRoom");
			this.oc.Enable("LiftMain1");
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x000844FC File Offset: 0x000826FC
		private void evt_from_lift_to_choices()
		{
			this.oc.Stop("LiftHallways");
			this.evt_choices_enter();
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x00084514 File Offset: 0x00082714
		private void evt_lift_hallways_enter()
		{
			this.oc.Play("LiftHallways");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_lift_halls", 2.5f);
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x00084550 File Offset: 0x00082750
		private void evt_lift_hallways_exit()
		{
			this.oc.Stop("LiftHallways");
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x00084573 File Offset: 0x00082773
		private void evt_trailerroom_enter()
		{
			this.oc.Play("TrailerRoom");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_trailer", 0.5f);
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000845AF File Offset: 0x000827AF
		private void evt_trailerroom_exit()
		{
			this.oc.Stop("TrailerRoom");
			this.am.StopAudio("amb_original_bendy_loop", false);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000845D4 File Offset: 0x000827D4
		private void evt_lift_main1_enter()
		{
			this.oc.Play("LiftMain1");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_lift_main1", 1.5f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_large", 0.5f);
			this.oc.Enable("LiftShaft");
			this.oc.Enable("Stairwell");
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00084655 File Offset: 0x00082855
		private void evt_lift_main1_exit()
		{
			this.oc.Stop("LiftMain1");
			this.am.StopAudio("amb_original_bendy_loop", false);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00084678 File Offset: 0x00082878
		private void evt_floor2_enter()
		{
			this.oc.Play("Level_11");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_11", 0.5f);
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x000846CF File Offset: 0x000828CF
		private void evt_floor2_exit()
		{
			this.oc.Stop("Level_11");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.StopAudio("amb_original_bendy_loop", false);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x00084704 File Offset: 0x00082904
		private void evt_floor3_enter()
		{
			this.oc.Play("Level_P");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.PlayAudio("amb_original_bendy_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_p", 0.5f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0.5f);
			this.oc.Enable("Level_P_Lab");
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00084788 File Offset: 0x00082988
		private void evt_floor3_exit()
		{
			this.oc.Stop("Level_P");
			this.am.StopAudio("amb_industrial_loop", false);
			this.am.StopAudio("amb_original_bendy_loop", false);
			this.oc.Disable("Level_P_Lab");
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x000847D8 File Offset: 0x000829D8
		private void evt_floor3_lab1_enter()
		{
			this.oc.Play("Level_P_Lab");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_p_lab", 2f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_corridor", 0.5f);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0008482C File Offset: 0x00082A2C
		private void evt_floor3_lab1_exit()
		{
			this.oc.Stop("Level_P_Lab");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_p", 0.5f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0.5f);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0008487D File Offset: 0x00082A7D
		private void evt_floor3_lab2_enter()
		{
			this.am.ToSnapshot("CH3Defaults", "mxs_level_p_lab", 2f);
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x00084899 File Offset: 0x00082A99
		private void evt_floor3_lab2_exit()
		{
			this.am.ToSnapshot("CH3Defaults", "mxs_level_p", 0.5f);
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x000848B8 File Offset: 0x00082AB8
		private void evt_floor4_enter()
		{
			this.oc.Play("Main");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_9", 0.5f);
			this.oc.Enable("Hallway");
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x00084930 File Offset: 0x00082B30
		private void evt_floor4_exit()
		{
			this.oc.Stop("Main");
			this.am.StopAudio("amb_original_horror_loop", false);
			this.am.StopAudio("amb_heavy_loop", false);
			this.am.StopAudio("amb_closeup_loop", false);
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00084980 File Offset: 0x00082B80
		private void evt_floor4_hall_enter()
		{
			this.oc.Play("Hallway");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_9_hall", 0.5f);
			this.oc.Enable("AlicesLair");
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x000849F7 File Offset: 0x00082BF7
		private void evt_floor4_hall_exit()
		{
			this.oc.Stop("Hallway");
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x00084A0C File Offset: 0x00082C0C
		private void evt_aliceslair_enter()
		{
			this.oc.Play("AlicesLair");
			this.am.PlayAudio("amb_ink_flood_loop");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.StopAudio("amb_heavy_loop", false);
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.ToSnapshot("CH3Defaults", "mxs_level_9_alice", 0.5f);
			this.oc.Enable("TortureRoom");
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x00084A95 File Offset: 0x00082C95
		private void evt_aliceslair_exit()
		{
			this.oc.Stop("AlicesLair");
			this.am.StopAudio("amb_ink_flood_loop", false);
			this.am.StopAudio("amb_industrial_loop", false);
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x00084ACC File Offset: 0x00082CCC
		private void evt_tortureroom_enter()
		{
			this.oc.Play("TortureRoom");
			this.am.PlayAudio("amb_heavy_loop");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_9_torture", 0.5f);
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00084B23 File Offset: 0x00082D23
		private void evt_tortureroom_exit()
		{
			this.oc.Stop("TortureRoom");
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00084B38 File Offset: 0x00082D38
		private void evt_floor5_common_enter()
		{
			this.oc.Play("Level_14_Common");
			this.oc.Enable("Level_14_Main");
			this.oc.Enable("InkFlood");
			this.oc.Enable("Labyrinth");
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00084B85 File Offset: 0x00082D85
		private void evt_floor5_common_exit()
		{
			this.oc.Stop("Level_14_Common");
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x00084B97 File Offset: 0x00082D97
		private void evt_floor5_enter()
		{
			this.oc.Play("Level_14_Main");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_14_main", 0.5f);
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x00084BC3 File Offset: 0x00082DC3
		private void evt_floor5_exit()
		{
			this.oc.Stop("Level_14_Main");
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00084BD5 File Offset: 0x00082DD5
		private void evt_inkflood_enter()
		{
			this.oc.Play("InkFlood");
			this.am.PlayAudio("amb_ink_flood_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_14_inkflood", 0.5f);
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x00084C11 File Offset: 0x00082E11
		private void evt_inkflood_exit()
		{
			this.oc.Stop("InkFlood");
			this.am.StopAudio("amb_ink_flood_loop", false);
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x00084C34 File Offset: 0x00082E34
		private void evt_labyrinth_enter()
		{
			this.oc.Play("Labyrinth");
			this.am.ToSnapshot("CH3Defaults", "mxs_level_14_labyrinth", 0.5f);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x00084C60 File Offset: 0x00082E60
		private void evt_labyrinth_exit()
		{
			this.oc.Stop("Labyrinth");
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x00084C72 File Offset: 0x00082E72
		private void evt_liftshaft_enter()
		{
			this.oc.Play("LiftShaft");
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x00084C84 File Offset: 0x00082E84
		private void evt_liftshaft_exit()
		{
			this.oc.Stop("LiftShaft");
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x00084C98 File Offset: 0x00082E98
		private void evt_ch3stairwells_enter()
		{
			this.oc.Play("Stairwell");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.ToSnapshot("CH3Defaults", "mxs_stairwell", 1f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_corridor", 0.5f);
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00084D09 File Offset: 0x00082F09
		private void evt_ch3stairwells_exit()
		{
			this.oc.Stop("Stairwell");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.StopAudio("amb_original_horror_loop", false);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00084D3D File Offset: 0x00082F3D
		private void evt_ch3stairwells_exit_to_level9()
		{
			this.oc.Stop("Stairwell");
			this.evt_floor4_enter();
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0.5f);
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x00084D70 File Offset: 0x00082F70
		private void evt_ch3stairwells_enter_from_level9()
		{
			this.oc.Play("Stairwell");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_original_horror_loop");
			this.am.StopAudio("amb_heavy_loop", false);
			this.am.ToSnapshot("CH3Defaults", "mxs_stairwell", 1f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_corridor", 0.5f);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x00084DF4 File Offset: 0x00082FF4
		private void evt_finale_enter()
		{
			this.oc.Play("Finale");
			this.am.ToSnapshot("CH3Defaults", "mxs_finale", 0.5f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reverb_cavern", 0.5f);
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00084E45 File Offset: 0x00083045
		private void evt_finale_exit()
		{
			this.oc.Stop("Finale");
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0.5f);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x00084E71 File Offset: 0x00083071
		private void evt_ch3_arrive_at_floor_1()
		{
			this.oc.Enable("Level_K");
			this.oc.Disable("Level_11");
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00084E93 File Offset: 0x00083093
		private void evt_ch3_arrive_at_floor_2()
		{
			this.oc.Enable("Level_11");
			this.oc.Disable("Level_K");
			this.oc.Disable("Level_P");
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00084EC5 File Offset: 0x000830C5
		private void evt_ch3_arrive_at_floor_3()
		{
			this.oc.Enable("Level_P");
			this.oc.Disable("Level_11");
			this.oc.Disable("Level_9");
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x00084EF7 File Offset: 0x000830F7
		private void evt_ch3_arrive_at_floor_4()
		{
			this.oc.Enable("Level_9");
			this.oc.Disable("Level_P");
			this.oc.Disable("Level_14");
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x00084F29 File Offset: 0x00083129
		private void evt_ch3_arrive_at_floor_5()
		{
			this.oc.Enable("Level_14");
			this.oc.Disable("Level_9");
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x00084F4B File Offset: 0x0008314B
		private void evt_CH3_save_point_01()
		{
			this.evt_ch3_arrive_at_floor_1();
			this.oc.Disable("Safehouse");
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x00084F63 File Offset: 0x00083163
		private void evt_CH3_save_point_02()
		{
			this.evt_darkhallway_exit();
			this.evt_heavenlytoys_enter();
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x00084F71 File Offset: 0x00083171
		private void evt_CH3_save_point_03()
		{
			this.am.InvokeEvent("evt_workshop_enter", 3f);
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00084F88 File Offset: 0x00083188
		private void evt_CH3_save_point_04()
		{
			this.evt_alice_reveal_complete();
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x00084F90 File Offset: 0x00083190
		private void evt_CH3_save_point_05()
		{
			this.oc.Destroy("ChoicesAngel", true);
			this.evt_choices_enter();
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x00084FA9 File Offset: 0x000831A9
		private void evt_CH3_save_point_06()
		{
			this.evt_choices_enter();
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x00084FB1 File Offset: 0x000831B1
		private void evt_CH3_save_point_07()
		{
			this.oc.Enable("TrailerRoom");
			this.oc.Enable("LiftMain1");
			this.evt_lift_hallways_enter();
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x00084FD9 File Offset: 0x000831D9
		private void evt_CH3_save_point_08()
		{
			this.evt_lift_main1_enter();
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x00084FE1 File Offset: 0x000831E1
		private void evt_CH3_save_point_09()
		{
			this.oc.Disable("Level_K");
			this.evt_floor4_enter();
			this.evt_lift_main1_exit();
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00084FFF File Offset: 0x000831FF
		private void evt_CH3_save_point_10()
		{
			this.evt_floor4_exit();
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00085007 File Offset: 0x00083207
		private void evt_CH3_save_point_11()
		{
			this.evt_floor4_enter();
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0008500F File Offset: 0x0008320F
		private void evt_CH3_save_point_12()
		{
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00085011 File Offset: 0x00083211
		private void evt_CH3_save_point_13()
		{
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x00085013 File Offset: 0x00083213
		private void evt_player_hit_by_boris()
		{
			this.am.PlayAudio("sfx_player_hit_by_boris");
			this.am.PlayAudio("vo_henry_injured");
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00085038 File Offset: 0x00083238
		private void evt_boris_death_melt()
		{
			this.am.PlayAudio("sfx_boris_death_melt");
			this.am.ToSnapshot("CharacterAnimations", "mxs_boris_death", 14f);
			this.am.StopAudioDelayed("sfx_boris_death_melt", 14f, false);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x00085088 File Offset: 0x00083288
		private void evt_bert_boss_startup()
		{
			this.am.ToSnapshot("CharacterAnimations", "mxs_bert_startup", 0f);
			this.am.PlayAudio("sfx_bert_boss_startup");
			this.am.PlayAudioDelayed("sfx_bert_hub_spin_start", 2f);
			this.am.StopAudioDelayed("sfx_bert_hub_spin_start", 14f, false);
			this.am.ToSnapshot("CharacterAnimations", "mxs_base", 17f);
			this.am.ToSnapshot("RideStorage", "mxs_boss_fight", 6f);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0008511E File Offset: 0x0008331E
		private void evt_bert_boss_head_reveal()
		{
			this.am.ToSnapshot("TMGAudioMixer", "mxs_bert_boss", 30f);
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0008513A File Offset: 0x0008333A
		private void evt_bert_hub_turn_start()
		{
			this.am.StopAudio("sfx_bert_hub_idle", false);
			this.am.PlayAudio("sfx_bert_hub_spinning");
			this.am.PlayAudio("sfx_bert_hub_chunk");
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0008516D File Offset: 0x0008336D
		private void evt_bert_hub_turn_stop()
		{
			this.am.PlayAudio("sfx_bert_hub_idle");
			this.am.StopAudio("sfx_bert_hub_spinning", false);
			this.am.PlayAudio("sfx_bert_hub_chunk");
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000851A0 File Offset: 0x000833A0
		private void evt_bert_arms_tired()
		{
			this.am.ToSnapshot("CharacterAnimations", "mxs_bert_tired", 3f);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x000851BC File Offset: 0x000833BC
		private void evt_bert_arms_restored()
		{
			this.am.ToSnapshot("CharacterAnimations", "mxs_base", 3f);
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000851D8 File Offset: 0x000833D8
		private void evt_bert_arm1_dead()
		{
			this.am.PlayAudio("sfx_bert_arm_debris");
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x000851EA File Offset: 0x000833EA
		private void evt_bert_arm2_dead()
		{
			this.am.PlayAudio("sfx_bert_arm_debris");
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x000851FC File Offset: 0x000833FC
		private void evt_bert_arm3_dead()
		{
			this.am.PlayAudio("sfx_bert_arm_debris");
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x0008520E File Offset: 0x0008340E
		private void evt_bert_arm4_dead()
		{
			this.am.PlayAudio("sfx_bert_arm_debris");
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x00085220 File Offset: 0x00083420
		private void evt_bert_boss_final_freakout()
		{
			this.am.PlayAudioDelayed("sfx_bert_boss_finale", 1.5f);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 10f);
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x00085251 File Offset: 0x00083451
		private void evt_bert_boss_defeated()
		{
			this.am.StopAudio("sfx_bert_hub_idle", false);
			this.am.ToSnapshot("RideStorage", "mxs_base", 2f);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x00085280 File Offset: 0x00083480
		private void evt_startinglift_sideroom_opened()
		{
			this.am.PlayAudio("amb_side_room_whispers", 8f);
			this.am.ToSnapshot("StartingLift", "DoorOpened", 0.5f);
			this.am.ToSnapshot("StartingLift", "DoorOpenedDestination", 6f);
			this.am.StopAudioDelayed("amb_side_room_rumble", 8f, false);
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x000852EC File Offset: 0x000834EC
		private void evt_accounting_exit_door_open()
		{
			this.am.PlayAudio("sfx_bridge_blend_loop");
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x000852FE File Offset: 0x000834FE
		private void evt_stage_entry_door_open()
		{
			this.am.PlayAudio("amb_stage_blend_loop");
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x00085310 File Offset: 0x00083510
		private void evt_swolen_searcher_appears()
		{
			this.am.PlayAudio("sfx_searcher_ink_burble");
			this.am.PlayAudio("sfx_searcher_ink_bubbles");
			this.am.PlayAudio("sfx_searcher_ink_splash");
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x00085342 File Offset: 0x00083542
		private void evt_ink_collected()
		{
			this.am.PlayAudio("sfx_ink_in_hand_loop");
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x00085354 File Offset: 0x00083554
		private void evt_ink_deposited()
		{
			this.am.StopAudio("sfx_ink_in_hand_loop", false);
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x00085367 File Offset: 0x00083567
		private void evt_ink_pipe_opens()
		{
			this.am.PlayAudio("sfx_ink_bath_pipe_opens");
			this.am.ToSnapshot("Bridge", "BaseMix", 6f);
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x00085393 File Offset: 0x00083593
		private void evt_headbanger_mixtrap_enter()
		{
			this.am.ToSnapshot("CharacterAnimations", "mxs_headbanger_mix", 2f);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x000853AF File Offset: 0x000835AF
		private void evt_headbanger_mixtrap_exit()
		{
			this.am.ToSnapshot("CharacterAnimations", "mxs_base", 2f);
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x000853CB File Offset: 0x000835CB
		private void evt_warehouse_door_open()
		{
			this.am.PlayAudio("sfx_warehouse_turns_on");
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x000853E0 File Offset: 0x000835E0
		private void evt_haunted_house_start()
		{
			this.am.PlayAudio("sfx_haunted_house_powerup", 2f);
			this.am.PlayAudio("sfx_creepy_laugh");
			this.am.PlayAudio("sfx_haunted_house_running_ink");
			this.am.PlayAudio("sfx_haunted_house_running_tracks");
			this.am.ToSnapshot("TMGAudioMixer", "mxs_alice_monologues", 2f);
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0008544C File Offset: 0x0008364C
		private void evt_haunted_house_cart_start()
		{
			this.am.StopAudio("sfx_creepy_laugh", false);
			this.am.PlayAudio("sfx_haunted_house_cart_loop");
			this.am.PlayAudio("sfx_haunted_house_cart_start");
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0008547F File Offset: 0x0008367F
		private void evt_haunted_house_cart_stop()
		{
			this.am.StopAudio("sfx_haunted_house_cart_loop", false);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00085494 File Offset: 0x00083694
		private void evt_haunted_house_cart_smashed()
		{
			this.am.PlayAudio("sfx_haunted_house_cart_smash");
			this.am.StopAudio("sfx_haunted_house_running_ink", false);
			this.am.StopAudio("sfx_haunted_house_running_tracks", false);
			this.am.ToSnapshot("TMGAudioMixer", "mxs_alice_monologues_finalCH4", 1f);
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x000854ED File Offset: 0x000836ED
		private void evt_default_env_enter()
		{
			this.am.PlayAudio("amb_original_ambience_loop");
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x000854FF File Offset: 0x000836FF
		private void evt_default_env_exit()
		{
			this.am.StopAudio("amb_original_ambience_loop", false);
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x00085512 File Offset: 0x00083712
		private void evt_starting_lift_enter()
		{
			this.am.PlayAudio("amb_side_room_rumble");
			this.oc.Play("StartingLift");
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x00085534 File Offset: 0x00083734
		private void evt_starting_lift_exit()
		{
			this.oc.Stop("StartingLift");
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x00085546 File Offset: 0x00083746
		private void evt_archives_room_enter()
		{
			this.oc.Play("Archives");
			this.am.StopAudio("amb_stage_blend_loop", false);
			this.oc.Enable("Bridge");
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x00085579 File Offset: 0x00083779
		private void evt_archives_room_exit()
		{
			this.oc.Stop("Archives");
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x0008558C File Offset: 0x0008378C
		private void evt_bridge_enter()
		{
			this.oc.Play("Bridge");
			this.oc.Enable("SpiralStairs");
			this.oc.Enable("Holding");
			this.oc.Destroy("StartingLift", true);
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x000855DA File Offset: 0x000837DA
		private void evt_bridge_exit()
		{
			this.oc.Stop("Bridge");
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000855EC File Offset: 0x000837EC
		private void evt_spiral_stairs_enter()
		{
			this.oc.Play("SpiralStairs");
			this.am.ToSnapshot("TMGAudioMixer", "mxs_alice_monologues", 1f);
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00085618 File Offset: 0x00083818
		private void evt_spiral_stairs_exit()
		{
			this.oc.Stop("SpiralStairs");
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 1f);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00085644 File Offset: 0x00083844
		private void evt_holding_room_enter()
		{
			this.oc.Play("Holding");
			this.oc.Enable("Vent");
			this.oc.Destroy("Archives", true);
			this.oc.Destroy("Bridge", true);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00085693 File Offset: 0x00083893
		private void evt_holding_room_exit()
		{
			this.oc.Stop("Holding");
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x000856A5 File Offset: 0x000838A5
		private void evt_holding_room2_enter()
		{
			this.am.ToSnapshot("Holding", "room2", 1f);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000856C1 File Offset: 0x000838C1
		private void evt_holding_room2_exit()
		{
			this.am.ToSnapshot("Holding", "room1", 1f);
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000856DD File Offset: 0x000838DD
		private void evt_vent_enter()
		{
			this.am.PlayAudio("sfx_vent_enter");
			this.oc.Play("Vent");
			this.oc.Enable("MapRoom");
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x00085710 File Offset: 0x00083910
		private void evt_vent_exit()
		{
			this.am.PlayAudio("sfx_vent_exit");
			this.oc.Play("MapRoom");
			this.oc.Stop("Vent");
			this.oc.Enable("Warehouse");
			this.oc.Destroy("SpiralStairs", true);
			this.oc.Destroy("Holding", true);
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x0008577F File Offset: 0x0008397F
		private void evt_map_room_enter()
		{
			this.oc.Play("MapRoom");
			this.am.ToSnapshot("PropsStatic", "maproom", 2f);
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x000857AB File Offset: 0x000839AB
		private void evt_map_room_exit()
		{
			this.oc.Stop("MapRoom");
			this.am.ToSnapshot("PropsStatic", "default", 2f);
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000857D8 File Offset: 0x000839D8
		private void evt_warehouse_enter()
		{
			this.oc.Play("Warehouse");
			this.oc.Destroy("Vent", true);
			this.oc.Enable("ResearchAndDesign");
			this.oc.Enable("ResearchAndDesign_Lower");
			this.oc.Enable("RideStorage");
			this.oc.Enable("Maintenance");
			this.oc.Enable("HauntedHouse");
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x00085856 File Offset: 0x00083A56
		private void evt_warehouse_exit()
		{
			this.oc.Stop("Warehouse");
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x00085868 File Offset: 0x00083A68
		private void evt_research_and_design_upper_enter()
		{
			this.oc.Play("ResearchAndDesign");
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0008587A File Offset: 0x00083A7A
		private void evt_research_and_design_upper_exit()
		{
			this.oc.Stop("ResearchAndDesign");
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x0008588C File Offset: 0x00083A8C
		private void evt_research_and_design_mix_enter()
		{
			this.am.ToSnapshot("ResearchAndDesign", "mxs_upper_occlusion", 3f);
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000858A8 File Offset: 0x00083AA8
		private void evt_research_and_design_mix_exit()
		{
			this.am.ToSnapshot("ResearchAndDesign", "mxs_base", 3f);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000858C4 File Offset: 0x00083AC4
		private void evt_research_and_design_lower_enter()
		{
			this.oc.Play("ResearchAndDesign_Lower");
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x000858D6 File Offset: 0x00083AD6
		private void evt_research_and_design_lower_exit()
		{
			this.oc.Stop("ResearchAndDesign_Lower");
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000858E8 File Offset: 0x00083AE8
		private void evt_ride_storage_enter()
		{
			this.oc.Play("RideStorage");
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x000858FA File Offset: 0x00083AFA
		private void evt_ride_storage_exit()
		{
			this.oc.Stop("RideStorage");
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x0008590C File Offset: 0x00083B0C
		private void evt_maintenance_enter()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.oc.Play("Maintenance");
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x0008592E File Offset: 0x00083B2E
		private void evt_maintenance_exit()
		{
			this.am.StopAudio("amb_original_horror_loop", false);
			this.oc.Stop("Maintenance");
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x00085951 File Offset: 0x00083B51
		private void evt_maintenance_upper_enter()
		{
			this.am.ToSnapshot("Maintenance", "upper", 3f);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x0008596D File Offset: 0x00083B6D
		private void evt_maintenance_upper_exit()
		{
			this.am.ToSnapshot("Maintenance", "lower", 2f);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00085989 File Offset: 0x00083B89
		private void evt_haunted_house_enter()
		{
			this.am.PlayAudio("amb_original_horror_loop");
			this.oc.Play("HauntedHouse");
			this.oc.Enable("Ballroom");
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000859BB File Offset: 0x00083BBB
		private void evt_haunted_house_exit()
		{
			this.am.StopAudio("amb_original_horror_loop", false);
			this.oc.Stop("HauntedHouse");
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000859E0 File Offset: 0x00083BE0
		private void evt_ballroom_enter()
		{
			this.am.StopAudio("amb_original_ambience_loop", false);
			this.oc.Play("Ballroom");
			this.oc.Destroy("MapRoom", true);
			this.oc.Destroy("ResearchAndDesign", true);
			this.oc.Destroy("ResearchAndDesign_Lower", true);
			this.oc.Destroy("Maintenance", true);
			this.oc.Destroy("RideStorage", true);
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x00085A63 File Offset: 0x00083C63
		private void evt_ballroom_exit()
		{
			this.oc.Stop("Ballroom");
			this.oc.Destroy("HauntedHouse", true);
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00085A86 File Offset: 0x00083C86
		private void evt_CH4_save_point_01()
		{
			this.oc.Stop("StartingLift");
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00085A98 File Offset: 0x00083C98
		private void evt_CH4_save_point_02()
		{
			this.evt_CH4_save_point_01();
			this.oc.Destroy("StartingLift", true);
			this.oc.Destroy("Archives", true);
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00085AC2 File Offset: 0x00083CC2
		private void evt_CH4_save_point_03()
		{
			this.evt_CH4_save_point_02();
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00085ACA File Offset: 0x00083CCA
		private void evt_CH4_save_point_04()
		{
			this.evt_CH4_save_point_03();
			this.oc.Play("Vent");
			this.oc.Enable("MapRoom");
			this.oc.Destroy("SpiralStairs", true);
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x00085B03 File Offset: 0x00083D03
		private void evt_CH4_save_point_05()
		{
			this.evt_CH4_save_point_04();
			this.oc.Stop("Vent");
			this.oc.Play("MapRoom");
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x00085B2B File Offset: 0x00083D2B
		private void evt_CH4_save_point_06()
		{
			this.oc.Destroy("Vent", true);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00085B3E File Offset: 0x00083D3E
		private void evt_CH4_save_point_07()
		{
			this.evt_CH4_save_point_06();
			this.evt_warehouse_enter();
			this.oc.Stop("MapRoom");
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00085B5C File Offset: 0x00083D5C
		private void evt_CH4_save_point_08()
		{
			this.oc.Stop("Warehouse");
			this.oc.Play("Warehouse");
			this.oc.Enable("ResearchAndDesign");
			this.oc.Enable("ResearchAndDesign_Lower");
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x00085BA9 File Offset: 0x00083DA9
		private void evt_CH4_save_point_09()
		{
			this.oc.Stop("Warehouse");
			this.oc.Play("Warehouse");
			this.oc.Enable("RideStorage");
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00085BDB File Offset: 0x00083DDB
		private void evt_CH4_save_point_10()
		{
			this.oc.Stop("Warehouse");
			this.oc.Play("Warehouse");
			this.oc.Enable("Maintenance");
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00085C0D File Offset: 0x00083E0D
		private void evt_CH4_save_point_11()
		{
			this.oc.Stop("Warehouse");
			this.oc.Play("Warehouse");
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00085C2F File Offset: 0x00083E2F
		private void evt_CH4_save_point_12()
		{
			this.evt_CH4_save_point_11();
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00085C37 File Offset: 0x00083E37
		private void evt_CH4_save_point_13()
		{
			this.evt_CH4_save_point_12();
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00085C3F File Offset: 0x00083E3F
		private void evt_CH4_save_point_14()
		{
			this.evt_CH4_save_point_13();
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00085C47 File Offset: 0x00083E47
		private void evt_CH4_save_point_15()
		{
			this.evt_CH4_save_point_14();
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00085C4F File Offset: 0x00083E4F
		private void evt_ch5_scene06_complete()
		{
			this.am.PlayAudio("sfx_scene07_rocks_crumble");
			this.am.PlayAudio("sfx_scene07_stones");
			this.am.PlayAudio("sfx_scene07_bendy_heartbeat");
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00085C81 File Offset: 0x00083E81
		private void evt_ch5_scene07_complete()
		{
			this.am.PlayAudio("sfx_scene07_shaking_loop");
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00085C93 File Offset: 0x00083E93
		private void evt_ch5_seeing_tool_active()
		{
			this.am.StopAudio("sfx_scene07_shaking_loop", false);
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00085CA8 File Offset: 0x00083EA8
		private void evt_ch5_boat_in_distance()
		{
			this.am.PlayAudio("sfx_boat_in_distance");
			this.am.StopAudio("sfx_scene07_rocks_crumble", false);
			this.am.StopAudio("sfx_scene07_stones", false);
			this.am.PlayAudio("sfx_boat_in_distance");
			this.am.PlayAudio("sfx_boat_launch");
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00085D08 File Offset: 0x00083F08
		private void evt_chute_brake_active()
		{
			this.am.PlayAudio("sfx_chutebrake_release_1");
			this.am.PlayAudio("sfx_chutebrake_release_2");
			this.am.PlayAudioDelayed("sfx_chutebrake_engage_1", 5f);
			this.am.PlayAudioDelayed("sfx_chutebrake_engage_2", 5f);
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00085D5F File Offset: 0x00083F5F
		private void evt_boat_chute_slide1()
		{
			this.am.PlayAudio("sfx_chute_slide1");
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00085D71 File Offset: 0x00083F71
		private void evt_boat_chute_slide2()
		{
			this.am.PlayAudio("sfx_chute_slide2");
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00085D83 File Offset: 0x00083F83
		private void evt_ch5_abyss_fall()
		{
			this.am.PlayAudio("sfx_abyss_fall");
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00085D95 File Offset: 0x00083F95
		private void evt_ch5_joey_office_hiding()
		{
			this.am.PlayAudio("test_tone_beep");
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00085DA7 File Offset: 0x00083FA7
		private void evt_ch5_puzzle_piece_added()
		{
			this.am.PlayAudio("sfx_pipe_piece_added");
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00085DB9 File Offset: 0x00083FB9
		private void evt_film_vault_door_cleared()
		{
			this.am.PlayAudio("sfx_ink_drained_puzzle");
			this.oc.Destroy("VaultPuzzle_Flood", false);
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00085DDC File Offset: 0x00083FDC
		private void evt_ch5_joey_speaks()
		{
			this.am.LerpMixerProperty("CH5 Ambience by Section", "WhistleVolume", -80f, 0.2f, false);
			this.am.StopAudioDelayed("amb_joey_dishes", 6f, false);
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00085E14 File Offset: 0x00084014
		private void evt_ch5_joey_kitchen_exit()
		{
			this.am.StopAudioDelayed("amb_joey_kitchen", 6f, false);
			this.am.StopAudio("amb_joey_whistle", false);
			this.am.PlayAudioDelayed("amb_chapter1_bake", 5.5f);
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00085E52 File Offset: 0x00084052
		private void evt_ch5_joey_ketchen_resume()
		{
			this.am.PlayAudio("amb_joey_dishes");
			this.am.PlayAudio("amb_joey_kitchen");
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00085E74 File Offset: 0x00084074
		private void evt_ch5_safehouse_enter()
		{
			this.oc.Play("Safehouse");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_bendy_loop");
			this.am.StopAudio("amb_wind_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_safehouse", 2.5f);
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00085EDC File Offset: 0x000840DC
		private void evt_ch5_safehouse_exit()
		{
			this.oc.Stop("Safehouse");
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00085EF0 File Offset: 0x000840F0
		private void evt_ch5_caves_enter()
		{
			this.oc.Play("Caves");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_wind_loop");
			this.am.StopAudio("amb_bendy_loop", false);
			this.am.StopAudio("amb_tunnel_loop", false);
			this.am.StopAudio("amb_airy_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_caves", 4f);
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x00085F7A File Offset: 0x0008417A
		private void evt_ch5_caves_exit()
		{
			this.oc.Stop("Caves");
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00085F8C File Offset: 0x0008418C
		private void evt_ch5_dock_enter()
		{
			this.oc.Play("Dock");
			this.am.StopAudio("amb_wind_loop", false);
			this.am.PlayAudio("amb_airy_loop");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_dock", 2f);
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00085FF5 File Offset: 0x000841F5
		private void evt_ch5_dock_exit()
		{
			this.oc.Stop("Dock");
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00086008 File Offset: 0x00084208
		private void evt_ch5_tunnels_enter()
		{
			this.oc.Play("Tunnels");
			this.am.PlayAudio("amb_tunnel_loop");
			this.am.PlayAudio("amb_flood_loop");
			this.am.StopAudio("amb_airy_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_tunnels", 2f);
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00086070 File Offset: 0x00084270
		private void evt_ch5_tunnels_exit()
		{
			this.oc.Stop("Tunnels");
			this.am.StopAudio("amb_flood_loop", false);
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x00086094 File Offset: 0x00084294
		private void evt_ch5_lost_harbour_enter()
		{
			this.oc.Play("LostHarbour");
			this.am.PlayAudio("amb_airy_loop");
			this.am.PlayAudio("amb_deep_loop");
			this.am.StopAudio("amb_tunnel_loop", false);
			this.am.StopAudio("amb_noisy_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_lost_harbour", 2f);
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x0008610D File Offset: 0x0008430D
		private void evt_ch5_lost_harbour_exit()
		{
			this.oc.Stop("LostHarbour");
			this.am.StopAudio("amb_airy_loop", false);
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x00086130 File Offset: 0x00084330
		private void evt_ch5_abyss_enter()
		{
			this.oc.Play("Abyss");
			this.am.PlayAudio("amb_deep_loop");
			this.am.PlayAudio("amb_noisy_loop");
			this.am.ToSnapshot("CH5 Defaults", "mxs_abyss", 2f);
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x00086187 File Offset: 0x00084387
		private void evt_ch5_abyss_exit()
		{
			this.oc.Stop("Abyss");
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x0008619C File Offset: 0x0008439C
		private void evt_ch5_administration_enter()
		{
			this.oc.Play("Administration");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_noisy_loop");
			this.am.StopAudio("amb_deep_loop", false);
			this.am.StopAudio("amb_industrial_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_administration", 4f);
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x00086215 File Offset: 0x00084415
		private void evt_ch5_administration_exit()
		{
			this.oc.Stop("Administration");
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x00086228 File Offset: 0x00084428
		private void evt_ch5_joeys_office_enter()
		{
			this.oc.Play("JoeysOffice");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_tunnel_loop");
			this.am.StopAudio("amb_noisy_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_joeys_office", 2f);
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x00086290 File Offset: 0x00084490
		private void evt_ch5_joeys_office_exit()
		{
			this.oc.Stop("JoeysOffice");
			this.am.StopAudio("amb_tunnel_loop", false);
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000862B4 File Offset: 0x000844B4
		private void evt_ch5_vault_puzzle_enter()
		{
			this.oc.Play("VaultPuzzle");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_noisy_loop");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.ToSnapshot("CH5 Defaults", "mxs_vault_puzzle", 2f);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x0008631B File Offset: 0x0008451B
		private void evt_ch5_vault_puzzle_exit()
		{
			this.oc.Stop("VaultPuzzle");
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x00086330 File Offset: 0x00084530
		private void evt_ch5_vault_enter()
		{
			this.oc.Play("Vault");
			this.am.PlayAudio("amb_closeup_loop");
			this.am.PlayAudio("amb_noisy_loop");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.StopAudio("amb_horror_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_vault", 2f);
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000863A8 File Offset: 0x000845A8
		private void evt_ch5_vault_exit()
		{
			this.oc.Stop("Vault");
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x000863BC File Offset: 0x000845BC
		private void evt_ch5_back_hall_enter()
		{
			this.oc.Play("BackHall");
			this.am.PlayAudio("amb_horror_loop");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.StopAudio("amb_closeup_loop", false);
			this.am.StopAudio("amb_noisy_loop", false);
			this.am.StopAudio("amb_airy_loop", false);
			this.am.ToSnapshot("CH5 Defaults", "mxs_back_hall", 2f);
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x00086446 File Offset: 0x00084646
		private void evt_ch5_back_hall_exit()
		{
			this.oc.Stop("BackHall");
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x00086458 File Offset: 0x00084658
		private void evt_ch5_giant_ink_machine_enter()
		{
			this.oc.Play("GiantInkMachine");
			this.am.PlayAudio("amb_bendy_loop");
			this.am.PlayAudio("amb_airy_loop");
			this.am.StopAudio("amb_industrial_loop", false);
			this.am.StopAudio("amb_horror_loop", false);
			this.am.LerpMixerProperty("CH5 Ambience by Section", "SteamVolume", 0f, 2f, true);
			this.am.ToSnapshot("CH5 Defaults", "mxs_giant_ink_machine", 2f);
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x000864F4 File Offset: 0x000846F4
		private void evt_ch5_giant_ink_machine_exit()
		{
			this.oc.Stop("GiantInkMachine");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.StopAudio("amb_bendy_loop", false);
			this.am.StopAudio("amb_airy_loop", false);
			this.am.LerpMixerProperty("CH5 Ambience by Section", "SteamVolume", -24f, 2f, true);
			this.am.ToSnapshot("CH5 Defaults", "mxs_throne_room", 2f);
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x0008657D File Offset: 0x0008477D
		private void evt_ch5_machine_interior_enter()
		{
			this.oc.Play("MachineInterior");
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x0008658F File Offset: 0x0008478F
		private void evt_ch5_machine_interior_exit()
		{
			this.oc.Stop("MachineInterior");
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x000865A4 File Offset: 0x000847A4
		private void evt_ch5_throne_room_enter()
		{
			this.oc.Play("ThroneRoom");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.PlayAudio("amb_wind_loop");
			this.am.ToSnapshot("CH5 Defaults", "mxs_throne_room", 2f);
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x000865FB File Offset: 0x000847FB
		private void evt_ch5_throne_room_exit()
		{
			this.oc.Stop("ThroneRoom");
			this.am.StopAudio("amb_industrial_loop", false);
			this.am.StopAudio("amb_wind_loop", false);
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x00086630 File Offset: 0x00084830
		private void evt_ch5_bendy_arena_enter()
		{
			this.oc.Play("BendyArena");
			this.am.PlayAudio("amb_industrial_loop");
			this.am.PlayAudio("amb_deep_loop");
			this.am.ToSnapshot("CH5 Defaults", "mxs_bendy_arena", 2f);
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00086687 File Offset: 0x00084887
		private void evt_ch5_bendy_arena_exit()
		{
			this.oc.Stop("BendyArena");
			this.am.StopAudio("amb_industrial_loop", false);
			this.am.StopAudio("amb_deep_loop", false);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x000866BC File Offset: 0x000848BC
		private void ResetMixers(int chapter = 0)
		{
			this.am.ToSnapshot("TMGAudioMixer", "mxs_base", 0f);
			this.am.ToSnapshot("S13BaseMixer", "mxs_reset", 0f);
			this.am.ToSnapshot("CharacterAnimations", "mxs_base", 0f);
			this.am.ToSnapshot("PropStatic", "default", 0f);
			switch (chapter)
			{
			case 1:
				this.am.ToSnapshot("CH1 Ambience by Section", "mxs_base", 0f);
				this.am.ToSnapshot("CH1Defaults", "mxs_base", 0f);
				this.am.ToSnapshot("CH1ScriptedEvents", "Base", 0f);
				return;
			case 2:
				this.am.ToSnapshot("CH2 Ambience by Section", "mxs_default", 0f);
				this.am.ToSnapshot("CH2Defaults", "Opening", 0f);
				this.am.ToSnapshot("Sewers", "Base", 0f);
				return;
			case 3:
				this.am.ToSnapshot("CH3 Ambience by Section", "mxs_ambience_base", 0f);
				this.am.ToSnapshot("CH3Defaults", "mxs_base", 0f);
				this.am.ToSnapshot("CH3Workshop", "1Active", 0f);
				return;
			case 4:
				this.am.ToSnapshot("CH4 Ambience by Section", "mxs_ambience_base", 0f);
				this.am.ToSnapshot("Bridge", "BathMuted", 0f);
				this.am.ToSnapshot("Holding", "room1", 0f);
				this.am.ToSnapshot("Maintenance", "upper", 0f);
				this.am.ToSnapshot("ResearchAndDesign", "mxs_base", 0f);
				this.am.ToSnapshot("RideStorage", "mxs_base", 0f);
				this.am.ToSnapshot("StartingLift", "BaseMix", 0f);
				return;
			case 5:
				this.am.ToSnapshot("CH5 Ambience by Section", "mxs_base", 0f);
				this.am.ToSnapshot("CH5Defaults", "mxs_base", 0f);
				this.am.ToSnapshot("CH5ScriptedEvents", "mxs_base", 0f);
				return;
			default:
				Debug.Log("No chapter selected, default mixers reset.", base.gameObject);
				return;
			}
		}

		// Token: 0x04001665 RID: 5733
		public S13AudioManager am;

		// Token: 0x04001666 RID: 5734
		public S13ObjectContainer oc;
	}
}
