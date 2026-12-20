using System;
using UnityEngine;

namespace Assets.Scripts.Game
{
	// Token: 0x020007FD RID: 2045
	public class CursorManager : MonoBehaviour
	{
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x00185C12 File Offset: 0x00183E12
		public static CursorManager Instance
		{
			get
			{
				return CursorManager.instance;
			}
		}

		// Token: 0x060038A9 RID: 14505 RVA: 0x00185C19 File Offset: 0x00183E19
		private void Awake()
		{
			CursorManager.instance = this;
			this.SetCursor(CursorManager.Icon.Default);
		}

		// Token: 0x060038AA RID: 14506 RVA: 0x00185C28 File Offset: 0x00183E28
		private void OnDestroy()
		{
			this.SetCursor(CursorManager.Icon.Default);
		}

		// Token: 0x060038AB RID: 14507 RVA: 0x00185C34 File Offset: 0x00183E34
		public void SetCursor(CursorManager.Icon icon)
		{
			if (!Platform.IsDesktop)
			{
				return;
			}
			if (UIGame.ControlScheme != ControlScheme.PC)
			{
				return;
			}
			switch (icon)
			{
			default:
				Cursor.SetCursor(this.defaultCursor, Vector2.zero, CursorMode.Auto);
				return;
			case CursorManager.Icon.Combat:
				Cursor.SetCursor(this.combatCursor, Vector2.zero, CursorMode.Auto);
				return;
			case CursorManager.Icon.Talk:
				Cursor.SetCursor(this.talkCursor, Vector2.zero, CursorMode.Auto);
				return;
			case CursorManager.Icon.Interact:
				Cursor.SetCursor(this.interactCursor, Vector2.zero, CursorMode.Auto);
				return;
			}
		}

		// Token: 0x04003734 RID: 14132
		[SerializeField]
		private Texture2D defaultCursor;

		// Token: 0x04003735 RID: 14133
		[SerializeField]
		private Texture2D combatCursor;

		// Token: 0x04003736 RID: 14134
		[SerializeField]
		private Texture2D talkCursor;

		// Token: 0x04003737 RID: 14135
		[SerializeField]
		private Texture2D interactCursor;

		// Token: 0x04003738 RID: 14136
		private static CursorManager instance;

		// Token: 0x02000E3C RID: 3644
		public enum Icon
		{
			// Token: 0x040053E6 RID: 21478
			Default,
			// Token: 0x040053E7 RID: 21479
			Combat,
			// Token: 0x040053E8 RID: 21480
			Talk,
			// Token: 0x040053E9 RID: 21481
			Interact
		}
	}
}
