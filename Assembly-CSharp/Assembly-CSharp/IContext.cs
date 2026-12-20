using System;
using System.Collections.Generic;

// Token: 0x020005DA RID: 1498
public interface IContext
{
	// Token: 0x06002570 RID: 9584
	void ContextSelect(int i);

	// Token: 0x06002571 RID: 9585
	void ShowContextMenu(IContext parent, List<string> args);
}
