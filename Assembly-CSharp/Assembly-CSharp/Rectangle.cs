using System;

// Token: 0x02000726 RID: 1830
public class Rectangle
{
	// Token: 0x060034C3 RID: 13507 RVA: 0x00171EF5 File Offset: 0x001700F5
	public Rectangle(int x, int y, int width, int height)
	{
		this.x = x;
		this.y = y;
		this.width = width;
		this.height = height;
	}

	// Token: 0x060034C4 RID: 13508 RVA: 0x00171F1C File Offset: 0x0017011C
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"x:",
			this.x.ToString(),
			", y:",
			this.y.ToString(),
			", width:",
			this.width.ToString(),
			", height:",
			this.height.ToString()
		});
	}

	// Token: 0x04003290 RID: 12944
	public int x;

	// Token: 0x04003291 RID: 12945
	public int y;

	// Token: 0x04003292 RID: 12946
	public int width;

	// Token: 0x04003293 RID: 12947
	public int height;
}
