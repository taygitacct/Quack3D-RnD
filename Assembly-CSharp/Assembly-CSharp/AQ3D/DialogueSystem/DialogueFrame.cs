using System;
using System.Collections.Generic;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000822 RID: 2082
	public class DialogueFrame
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600393B RID: 14651 RVA: 0x001887A4 File Offset: 0x001869A4
		public bool HasChoices
		{
			get
			{
				return this.Choices != null && this.Choices.Length != 0 && this.IsDialog;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600393C RID: 14652 RVA: 0x001887BF File Offset: 0x001869BF
		public bool IsCinematic
		{
			get
			{
				return this.FrameType == DialogueFrameType.CinematicOnly || this.FrameType == DialogueFrameType.Mixed;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x001887D5 File Offset: 0x001869D5
		public bool IsDialog
		{
			get
			{
				return this.FrameType == DialogueFrameType.DialogOnly || this.FrameType == DialogueFrameType.Mixed;
			}
		}

		// Token: 0x0400385E RID: 14430
		public int ID;

		// Token: 0x0400385F RID: 14431
		public DialogueFrameType FrameType;

		// Token: 0x04003860 RID: 14432
		public float frameTime;

		// Token: 0x04003861 RID: 14433
		public bool timedFrame;

		// Token: 0x04003862 RID: 14434
		public int dialogueScenePosition;

		// Token: 0x04003863 RID: 14435
		public float dialogueSceneRotation;

		// Token: 0x04003864 RID: 14436
		public string DialogueName;

		// Token: 0x04003865 RID: 14437
		public string DialogueTitle;

		// Token: 0x04003866 RID: 14438
		public string DialogueText;

		// Token: 0x04003867 RID: 14439
		public int alignment;

		// Token: 0x04003868 RID: 14440
		public float CameraShakeIntensity;

		// Token: 0x04003869 RID: 14441
		public float CameraShakeDuration;

		// Token: 0x0400386A RID: 14442
		public string CutsceneName;

		// Token: 0x0400386B RID: 14443
		public bool StopMixedCutscenes;

		// Token: 0x0400386C RID: 14444
		public DialogueFadeType dialogueFadeType;

		// Token: 0x0400386D RID: 14445
		public float fadeDuration;

		// Token: 0x0400386E RID: 14446
		public Color fadeInColor;

		// Token: 0x0400386F RID: 14447
		public Color fadeOutColor;

		// Token: 0x04003870 RID: 14448
		public bool FadeTextInFront;

		// Token: 0x04003871 RID: 14449
		public DialogueFrameAction[] FrameActions = new DialogueFrameAction[0];

		// Token: 0x04003872 RID: 14450
		public List<SlotPosition> SlotData;

		// Token: 0x04003873 RID: 14451
		public int ShotGroupID;

		// Token: 0x04003874 RID: 14452
		public int CameraLayers = -1;

		// Token: 0x04003875 RID: 14453
		public float FadeHoldAfterEndTime;

		// Token: 0x04003876 RID: 14454
		public float FadeInAfterEndTime;

		// Token: 0x04003877 RID: 14455
		public bool HideBubble;

		// Token: 0x04003878 RID: 14456
		public int BubblePosition;

		// Token: 0x04003879 RID: 14457
		public int BubbleStyle;

		// Token: 0x0400387A RID: 14458
		public int TextAlignment;

		// Token: 0x0400387B RID: 14459
		public bool TextTyper;

		// Token: 0x0400387C RID: 14460
		public int TyperSpeed;

		// Token: 0x0400387D RID: 14461
		public int NextFrameID;

		// Token: 0x0400387E RID: 14462
		public DialogueChoice[] Choices;

		// Token: 0x0400387F RID: 14463
		public float OrbitSpeed;

		// Token: 0x04003880 RID: 14464
		public int OrbitTarget;

		// Token: 0x04003881 RID: 14465
		public ComVector3 OrbitOffset;

		// Token: 0x04003882 RID: 14466
		public bool LerpShot;

		// Token: 0x04003883 RID: 14467
		public bool LerpPositions;

		// Token: 0x04003884 RID: 14468
		public float LerpTime;

		// Token: 0x04003885 RID: 14469
		public int LerpEasing;
	}
}
