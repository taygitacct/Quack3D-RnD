using System;
using System.Collections.Generic;

// Token: 0x02000485 RID: 1157
public class DialogueSaveFrame
{
	// Token: 0x04001BF8 RID: 7160
	public int ID;

	// Token: 0x04001BF9 RID: 7161
	public string DialogueText;

	// Token: 0x04001BFA RID: 7162
	public string DialogueName;

	// Token: 0x04001BFB RID: 7163
	public string DialogueTitle;

	// Token: 0x04001BFC RID: 7164
	public string CutsceneName;

	// Token: 0x04001BFD RID: 7165
	public string FadeInColor;

	// Token: 0x04001BFE RID: 7166
	public string FadeOutColor;

	// Token: 0x04001BFF RID: 7167
	public int FrameType;

	// Token: 0x04001C00 RID: 7168
	public int alignment;

	// Token: 0x04001C01 RID: 7169
	public int dialogueScenePosition;

	// Token: 0x04001C02 RID: 7170
	public int BubblePosition;

	// Token: 0x04001C03 RID: 7171
	public int BubbleStyle;

	// Token: 0x04001C04 RID: 7172
	public int TextAlignment;

	// Token: 0x04001C05 RID: 7173
	public int TyperSpeed;

	// Token: 0x04001C06 RID: 7174
	public int FadeType;

	// Token: 0x04001C07 RID: 7175
	public float dialogueSceneRotation;

	// Token: 0x04001C08 RID: 7176
	public float CameraShakeIntensity;

	// Token: 0x04001C09 RID: 7177
	public float CameraShakeDuration;

	// Token: 0x04001C0A RID: 7178
	public float FadeHoldAfterEndTime;

	// Token: 0x04001C0B RID: 7179
	public float FadeInAfterEndTime;

	// Token: 0x04001C0C RID: 7180
	public float FrameTime;

	// Token: 0x04001C0D RID: 7181
	public float FadeDuration;

	// Token: 0x04001C0E RID: 7182
	public bool StopMixedCutscenes;

	// Token: 0x04001C0F RID: 7183
	public bool HideBubble;

	// Token: 0x04001C10 RID: 7184
	public bool TextTyper;

	// Token: 0x04001C11 RID: 7185
	public bool TimedFrame;

	// Token: 0x04001C12 RID: 7186
	public bool FadeTextInFront;

	// Token: 0x04001C13 RID: 7187
	public int NextFrameID;

	// Token: 0x04001C14 RID: 7188
	public int OrbitTarget;

	// Token: 0x04001C15 RID: 7189
	public int LerpEasing;

	// Token: 0x04001C16 RID: 7190
	public float OrbitSpeed;

	// Token: 0x04001C17 RID: 7191
	public float OrbitOffsetX;

	// Token: 0x04001C18 RID: 7192
	public float OrbitOffsetY;

	// Token: 0x04001C19 RID: 7193
	public float OrbitOffsetZ;

	// Token: 0x04001C1A RID: 7194
	public float LerpTime;

	// Token: 0x04001C1B RID: 7195
	public bool LerpShot;

	// Token: 0x04001C1C RID: 7196
	public bool LerpPositions;

	// Token: 0x04001C1D RID: 7197
	public int CameraLayers;

	// Token: 0x04001C1E RID: 7198
	public int ShotGroupID;

	// Token: 0x04001C1F RID: 7199
	public List<DialogueSaveShotSlot> ShotSlots;

	// Token: 0x04001C20 RID: 7200
	public List<DialogueSaveOffset> Offsets;

	// Token: 0x04001C21 RID: 7201
	public List<DialogueSaveAction> Actions;

	// Token: 0x04001C22 RID: 7202
	public List<DialogueSaveChoice> Choices;
}
