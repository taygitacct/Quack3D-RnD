using System;
using System.Collections.Generic;

namespace Assets.Scripts.Game
{
	// Token: 0x020007FC RID: 2044
	public static class Colors
	{
		// Token: 0x060038A7 RID: 14503 RVA: 0x00185C0A File Offset: 0x00183E0A
		public static void Init(Dictionary<int, ComColor> colorMap)
		{
			Colors.Map = colorMap;
		}

		// Token: 0x04003733 RID: 14131
		public static Dictionary<int, ComColor> Map;
	}
}
