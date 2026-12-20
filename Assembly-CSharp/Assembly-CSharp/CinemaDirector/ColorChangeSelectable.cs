using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x02000889 RID: 2185
	[CutsceneItem("uGUI", "Change Color Selectable", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ColorChangeSelectable : CinemaActorAction, IRevertable
	{
		// Token: 0x06003B5A RID: 15194 RVA: 0x00192924 File Offset: 0x00190B24
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Selectable component = transform.GetComponent<Selectable>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "colors", component.colors));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B5B RID: 15195 RVA: 0x0019299C File Offset: 0x00190B9C
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Selectable component = actor.GetComponent<Selectable>();
				if (component != null)
				{
					switch (this.colorField)
					{
					case ColorChangeSelectable.ColorBlockChoices.normalColor:
						this.initialColor = component.colors.normalColor;
						return;
					case ColorChangeSelectable.ColorBlockChoices.highlightedColor:
						this.initialColor = component.colors.highlightedColor;
						return;
					case ColorChangeSelectable.ColorBlockChoices.pressedColor:
						this.initialColor = component.colors.pressedColor;
						return;
					case ColorChangeSelectable.ColorBlockChoices.disabledColor:
						this.initialColor = component.colors.disabledColor;
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06003B5C RID: 15196 RVA: 0x00192A36 File Offset: 0x00190C36
		public override void SetTime(GameObject actor, float time, float deltaTime)
		{
			if (actor != null && time > 0f && time <= base.Duration)
			{
				this.UpdateTime(actor, time, deltaTime);
			}
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x00192A5C File Offset: 0x00190C5C
		public override void UpdateTime(GameObject actor, float runningTime, float deltaTime)
		{
			if (actor != null)
			{
				float t = runningTime / base.Duration;
				Selectable component = actor.GetComponent<Selectable>();
				if (component != null)
				{
					ColorBlock colors = component.colors;
					Color color = Color.Lerp(this.initialColor, this.colorValue, t);
					switch (this.colorField)
					{
					case ColorChangeSelectable.ColorBlockChoices.normalColor:
						colors.normalColor = color;
						break;
					case ColorChangeSelectable.ColorBlockChoices.highlightedColor:
						colors.highlightedColor = color;
						break;
					case ColorChangeSelectable.ColorBlockChoices.pressedColor:
						colors.pressedColor = color;
						break;
					case ColorChangeSelectable.ColorBlockChoices.disabledColor:
						colors.disabledColor = color;
						break;
					}
					component.colors = colors;
				}
			}
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x00192AF8 File Offset: 0x00190CF8
		public override void End(GameObject actor)
		{
			if (actor != null)
			{
				Selectable component = actor.GetComponent<Selectable>();
				if (component != null)
				{
					ColorBlock colors = component.colors;
					switch (this.colorField)
					{
					case ColorChangeSelectable.ColorBlockChoices.normalColor:
						colors.normalColor = this.colorValue;
						break;
					case ColorChangeSelectable.ColorBlockChoices.highlightedColor:
						colors.highlightedColor = this.colorValue;
						break;
					case ColorChangeSelectable.ColorBlockChoices.pressedColor:
						colors.pressedColor = this.colorValue;
						break;
					case ColorChangeSelectable.ColorBlockChoices.disabledColor:
						colors.disabledColor = this.colorValue;
						break;
					}
					if (component != null)
					{
						component.colors = colors;
					}
				}
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06003B5F RID: 15199 RVA: 0x00192B91 File Offset: 0x00190D91
		// (set) Token: 0x06003B60 RID: 15200 RVA: 0x00192B99 File Offset: 0x00190D99
		public RevertMode EditorRevertMode
		{
			get
			{
				return this.editorRevertMode;
			}
			set
			{
				this.editorRevertMode = value;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06003B61 RID: 15201 RVA: 0x00192BA2 File Offset: 0x00190DA2
		// (set) Token: 0x06003B62 RID: 15202 RVA: 0x00192BAA File Offset: 0x00190DAA
		public RevertMode RuntimeRevertMode
		{
			get
			{
				return this.runtimeRevertMode;
			}
			set
			{
				this.runtimeRevertMode = value;
			}
		}

		// Token: 0x04003A15 RID: 14869
		[SerializeField]
		public ColorChangeSelectable.ColorBlockChoices colorField;

		// Token: 0x04003A16 RID: 14870
		[SerializeField]
		private Color colorValue = Color.white;

		// Token: 0x04003A17 RID: 14871
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A18 RID: 14872
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003A19 RID: 14873
		private Color initialColor;

		// Token: 0x02000E57 RID: 3671
		public enum ColorBlockChoices
		{
			// Token: 0x04005487 RID: 21639
			normalColor,
			// Token: 0x04005488 RID: 21640
			highlightedColor,
			// Token: 0x04005489 RID: 21641
			pressedColor,
			// Token: 0x0400548A RID: 21642
			disabledColor
		}
	}
}
