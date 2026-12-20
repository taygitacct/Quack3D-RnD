using System;

// Token: 0x02000256 RID: 598
internal class ResponseItemModifierReroll : Response
{
	// Token: 0x06001006 RID: 4102 RVA: 0x0005DCA4 File Offset: 0x0005BEA4
	public ResponseItemModifierReroll(ItemModifier mod)
	{
		this.modifier = mod;
		this.type = 10;
		this.cmd = 20;
	}

	// Token: 0x04000BD2 RID: 3026
	public ItemModifier modifier;
}
