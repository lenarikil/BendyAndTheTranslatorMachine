using System;

namespace InControl
{
	// Token: 0x02000303 RID: 771
	public enum InputControlType
	{
		// Token: 0x04001C04 RID: 7172
		None,
		// Token: 0x04001C05 RID: 7173
		LeftStickUp,
		// Token: 0x04001C06 RID: 7174
		LeftStickDown,
		// Token: 0x04001C07 RID: 7175
		LeftStickLeft,
		// Token: 0x04001C08 RID: 7176
		LeftStickRight,
		// Token: 0x04001C09 RID: 7177
		LeftStickButton,
		// Token: 0x04001C0A RID: 7178
		RightStickUp,
		// Token: 0x04001C0B RID: 7179
		RightStickDown,
		// Token: 0x04001C0C RID: 7180
		RightStickLeft,
		// Token: 0x04001C0D RID: 7181
		RightStickRight,
		// Token: 0x04001C0E RID: 7182
		RightStickButton,
		// Token: 0x04001C0F RID: 7183
		DPadUp,
		// Token: 0x04001C10 RID: 7184
		DPadDown,
		// Token: 0x04001C11 RID: 7185
		DPadLeft,
		// Token: 0x04001C12 RID: 7186
		DPadRight,
		// Token: 0x04001C13 RID: 7187
		LeftTrigger,
		// Token: 0x04001C14 RID: 7188
		RightTrigger,
		// Token: 0x04001C15 RID: 7189
		LeftBumper,
		// Token: 0x04001C16 RID: 7190
		RightBumper,
		// Token: 0x04001C17 RID: 7191
		Action1,
		// Token: 0x04001C18 RID: 7192
		Action2,
		// Token: 0x04001C19 RID: 7193
		Action3,
		// Token: 0x04001C1A RID: 7194
		Action4,
		// Token: 0x04001C1B RID: 7195
		Action5,
		// Token: 0x04001C1C RID: 7196
		Action6,
		// Token: 0x04001C1D RID: 7197
		Action7,
		// Token: 0x04001C1E RID: 7198
		Action8,
		// Token: 0x04001C1F RID: 7199
		Action9,
		// Token: 0x04001C20 RID: 7200
		Action10,
		// Token: 0x04001C21 RID: 7201
		Action11,
		// Token: 0x04001C22 RID: 7202
		Action12,
		// Token: 0x04001C23 RID: 7203
		Back = 100,
		// Token: 0x04001C24 RID: 7204
		Start,
		// Token: 0x04001C25 RID: 7205
		Select,
		// Token: 0x04001C26 RID: 7206
		System,
		// Token: 0x04001C27 RID: 7207
		Options,
		// Token: 0x04001C28 RID: 7208
		Pause,
		// Token: 0x04001C29 RID: 7209
		Menu,
		// Token: 0x04001C2A RID: 7210
		Share,
		// Token: 0x04001C2B RID: 7211
		Home,
		// Token: 0x04001C2C RID: 7212
		View,
		// Token: 0x04001C2D RID: 7213
		Power,
		// Token: 0x04001C2E RID: 7214
		Capture,
		// Token: 0x04001C2F RID: 7215
		Plus,
		// Token: 0x04001C30 RID: 7216
		Minus,
		// Token: 0x04001C31 RID: 7217
		PedalLeft = 150,
		// Token: 0x04001C32 RID: 7218
		PedalRight,
		// Token: 0x04001C33 RID: 7219
		PedalMiddle,
		// Token: 0x04001C34 RID: 7220
		GearUp,
		// Token: 0x04001C35 RID: 7221
		GearDown,
		// Token: 0x04001C36 RID: 7222
		Pitch = 200,
		// Token: 0x04001C37 RID: 7223
		Roll,
		// Token: 0x04001C38 RID: 7224
		Yaw,
		// Token: 0x04001C39 RID: 7225
		ThrottleUp,
		// Token: 0x04001C3A RID: 7226
		ThrottleDown,
		// Token: 0x04001C3B RID: 7227
		ThrottleLeft,
		// Token: 0x04001C3C RID: 7228
		ThrottleRight,
		// Token: 0x04001C3D RID: 7229
		POVUp,
		// Token: 0x04001C3E RID: 7230
		POVDown,
		// Token: 0x04001C3F RID: 7231
		POVLeft,
		// Token: 0x04001C40 RID: 7232
		POVRight,
		// Token: 0x04001C41 RID: 7233
		TiltX = 250,
		// Token: 0x04001C42 RID: 7234
		TiltY,
		// Token: 0x04001C43 RID: 7235
		TiltZ,
		// Token: 0x04001C44 RID: 7236
		ScrollWheel,
		// Token: 0x04001C45 RID: 7237
		[Obsolete("Use InputControlType.TouchPadButton instead.", true)]
		TouchPadTap,
		// Token: 0x04001C46 RID: 7238
		TouchPadButton,
		// Token: 0x04001C47 RID: 7239
		TouchPadXAxis,
		// Token: 0x04001C48 RID: 7240
		TouchPadYAxis,
		// Token: 0x04001C49 RID: 7241
		LeftSL,
		// Token: 0x04001C4A RID: 7242
		LeftSR,
		// Token: 0x04001C4B RID: 7243
		RightSL,
		// Token: 0x04001C4C RID: 7244
		RightSR,
		// Token: 0x04001C4D RID: 7245
		Command = 300,
		// Token: 0x04001C4E RID: 7246
		LeftStickX,
		// Token: 0x04001C4F RID: 7247
		LeftStickY,
		// Token: 0x04001C50 RID: 7248
		RightStickX,
		// Token: 0x04001C51 RID: 7249
		RightStickY,
		// Token: 0x04001C52 RID: 7250
		DPadX,
		// Token: 0x04001C53 RID: 7251
		DPadY,
		// Token: 0x04001C54 RID: 7252
		Analog0 = 400,
		// Token: 0x04001C55 RID: 7253
		Analog1,
		// Token: 0x04001C56 RID: 7254
		Analog2,
		// Token: 0x04001C57 RID: 7255
		Analog3,
		// Token: 0x04001C58 RID: 7256
		Analog4,
		// Token: 0x04001C59 RID: 7257
		Analog5,
		// Token: 0x04001C5A RID: 7258
		Analog6,
		// Token: 0x04001C5B RID: 7259
		Analog7,
		// Token: 0x04001C5C RID: 7260
		Analog8,
		// Token: 0x04001C5D RID: 7261
		Analog9,
		// Token: 0x04001C5E RID: 7262
		Analog10,
		// Token: 0x04001C5F RID: 7263
		Analog11,
		// Token: 0x04001C60 RID: 7264
		Analog12,
		// Token: 0x04001C61 RID: 7265
		Analog13,
		// Token: 0x04001C62 RID: 7266
		Analog14,
		// Token: 0x04001C63 RID: 7267
		Analog15,
		// Token: 0x04001C64 RID: 7268
		Analog16,
		// Token: 0x04001C65 RID: 7269
		Analog17,
		// Token: 0x04001C66 RID: 7270
		Analog18,
		// Token: 0x04001C67 RID: 7271
		Analog19,
		// Token: 0x04001C68 RID: 7272
		Button0 = 500,
		// Token: 0x04001C69 RID: 7273
		Button1,
		// Token: 0x04001C6A RID: 7274
		Button2,
		// Token: 0x04001C6B RID: 7275
		Button3,
		// Token: 0x04001C6C RID: 7276
		Button4,
		// Token: 0x04001C6D RID: 7277
		Button5,
		// Token: 0x04001C6E RID: 7278
		Button6,
		// Token: 0x04001C6F RID: 7279
		Button7,
		// Token: 0x04001C70 RID: 7280
		Button8,
		// Token: 0x04001C71 RID: 7281
		Button9,
		// Token: 0x04001C72 RID: 7282
		Button10,
		// Token: 0x04001C73 RID: 7283
		Button11,
		// Token: 0x04001C74 RID: 7284
		Button12,
		// Token: 0x04001C75 RID: 7285
		Button13,
		// Token: 0x04001C76 RID: 7286
		Button14,
		// Token: 0x04001C77 RID: 7287
		Button15,
		// Token: 0x04001C78 RID: 7288
		Button16,
		// Token: 0x04001C79 RID: 7289
		Button17,
		// Token: 0x04001C7A RID: 7290
		Button18,
		// Token: 0x04001C7B RID: 7291
		Button19,
		// Token: 0x04001C7C RID: 7292
		Count
	}
}
