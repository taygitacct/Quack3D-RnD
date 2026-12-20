using System;
using System.Collections.Generic;

// Token: 0x020005DF RID: 1503
public interface IiconsContext
{
	// Token: 0x06002597 RID: 9623
	void ContextSelect(int i);

	// Token: 0x06002598 RID: 9624
	void ShowContextMenu(IiconsContext parent, List<string> args, List<UIContextIconsMenu.IconImg> imgIcons);
}
