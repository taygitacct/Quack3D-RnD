using System;

// Token: 0x02000024 RID: 36
public class FilmFormat
{
	// Token: 0x0600010E RID: 270 RVA: 0x000094E5 File Offset: 0x000076E5
	public FilmFormat(string name, float filmWidth, float filmHeight, float aspectRatio, ScreenSize[] screenSizes)
	{
		this.name = name;
		this.filmWidth = filmWidth;
		this.filmHeight = filmHeight;
		this.aspectRatio = aspectRatio;
		this.screenSizes = screenSizes;
	}

	// Token: 0x040000F6 RID: 246
	public string name;

	// Token: 0x040000F7 RID: 247
	public float filmWidth;

	// Token: 0x040000F8 RID: 248
	public float filmHeight;

	// Token: 0x040000F9 RID: 249
	public readonly float aspectRatio;

	// Token: 0x040000FA RID: 250
	public ScreenSize[] screenSizes;
}
