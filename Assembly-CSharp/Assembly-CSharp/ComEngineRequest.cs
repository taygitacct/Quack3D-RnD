using System;
using System.Collections.Generic;

// Token: 0x02000405 RID: 1029
public class ComEngineRequest
{
	// Token: 0x04001AB3 RID: 6835
	public string Id;

	// Token: 0x04001AB4 RID: 6836
	public string CreatedAt;

	// Token: 0x04001AB5 RID: 6837
	public int UserID;

	// Token: 0x04001AB6 RID: 6838
	public string Dev;

	// Token: 0x04001AB7 RID: 6839
	public string Agent;

	// Token: 0x04001AB8 RID: 6840
	public string Title;

	// Token: 0x04001AB9 RID: 6841
	public string Category;

	// Token: 0x04001ABA RID: 6842
	public string Problem;

	// Token: 0x04001ABB RID: 6843
	public string Gap;

	// Token: 0x04001ABC RID: 6844
	public string ProposedShape;

	// Token: 0x04001ABD RID: 6845
	public string Workaround;

	// Token: 0x04001ABE RID: 6846
	public List<string> ExampleDocIds = new List<string>();

	// Token: 0x04001ABF RID: 6847
	public string Status = "new";

	// Token: 0x04001AC0 RID: 6848
	public int Votes;
}
