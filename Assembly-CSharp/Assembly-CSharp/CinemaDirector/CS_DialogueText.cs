using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D6 RID: 2262
	[CutsceneItem("Artix", "Dialogue Text", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CS_DialogueText : CinemaGlobalEvent
	{
		// Token: 0x06003D48 RID: 15688 RVA: 0x00199458 File Offset: 0x00197658
		public override void Trigger()
		{
			DialogueOverlay.ShowCinematicText(this.Name, this.Title, this.Text, (int)this.Pointer, (int)this.BubblePosition, (int)this.TextAlignment, this.Hide, this.TypeText, this.TextOnly, (int)this.BubbleStyle);
		}

		// Token: 0x04003AEC RID: 15084
		public string Name;

		// Token: 0x04003AED RID: 15085
		public string Title;

		// Token: 0x04003AEE RID: 15086
		[TextArea(2, 6)]
		public string Text;

		// Token: 0x04003AEF RID: 15087
		[Tooltip("Where the speaker pointer sits along the bubble")]
		public CS_DialogueText.PointerSpot Pointer = CS_DialogueText.PointerSpot.Middle;

		// Token: 0x04003AF0 RID: 15088
		[Tooltip("Bubble at the bottom or the top of the screen")]
		public CS_DialogueText.BubbleSpot BubblePosition;

		// Token: 0x04003AF1 RID: 15089
		[Tooltip("The bubble's look")]
		public CS_DialogueText.BubbleLook BubbleStyle;

		// Token: 0x04003AF2 RID: 15090
		[Tooltip("How the dialogue text lines up")]
		public CS_DialogueText.TextAlign TextAlignment;

		// Token: 0x04003AF3 RID: 15091
		[Tooltip("Type the text out instead of showing it all at once")]
		public bool TypeText;

		// Token: 0x04003AF4 RID: 15092
		[Tooltip("Hide the bubble instead of showing text")]
		public bool Hide;

		// Token: 0x04003AF5 RID: 15093
		[Tooltip("Show the text without the bubble behind it (outlined so it reads over the scene)")]
		public bool TextOnly;

		// Token: 0x02000E61 RID: 3681
		public enum PointerSpot
		{
			// Token: 0x040054AA RID: 21674
			FarLeft,
			// Token: 0x040054AB RID: 21675
			Left4,
			// Token: 0x040054AC RID: 21676
			Left3,
			// Token: 0x040054AD RID: 21677
			Left2,
			// Token: 0x040054AE RID: 21678
			Left1,
			// Token: 0x040054AF RID: 21679
			Middle,
			// Token: 0x040054B0 RID: 21680
			Right1,
			// Token: 0x040054B1 RID: 21681
			Right2,
			// Token: 0x040054B2 RID: 21682
			Right3,
			// Token: 0x040054B3 RID: 21683
			Right4,
			// Token: 0x040054B4 RID: 21684
			FarRight,
			// Token: 0x040054B5 RID: 21685
			None
		}

		// Token: 0x02000E62 RID: 3682
		public enum BubbleSpot
		{
			// Token: 0x040054B7 RID: 21687
			Bottom,
			// Token: 0x040054B8 RID: 21688
			Top,
			// Token: 0x040054B9 RID: 21689
			Middle
		}

		// Token: 0x02000E63 RID: 3683
		public enum BubbleLook
		{
			// Token: 0x040054BB RID: 21691
			Speech,
			// Token: 0x040054BC RID: 21692
			Narrator,
			// Token: 0x040054BD RID: 21693
			System,
			// Token: 0x040054BE RID: 21694
			Shout,
			// Token: 0x040054BF RID: 21695
			Whisper,
			// Token: 0x040054C0 RID: 21696
			Thought
		}

		// Token: 0x02000E64 RID: 3684
		public enum TextAlign
		{
			// Token: 0x040054C2 RID: 21698
			Left,
			// Token: 0x040054C3 RID: 21699
			Center,
			// Token: 0x040054C4 RID: 21700
			Right,
			// Token: 0x040054C5 RID: 21701
			Justified
		}
	}
}
