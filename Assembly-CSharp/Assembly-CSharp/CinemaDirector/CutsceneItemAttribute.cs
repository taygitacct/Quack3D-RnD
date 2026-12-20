using System;

namespace CinemaDirector
{
	// Token: 0x020008B4 RID: 2228
	[AttributeUsage(AttributeTargets.Class)]
	public class CutsceneItemAttribute : Attribute
	{
		// Token: 0x06003C71 RID: 15473 RVA: 0x001963C2 File Offset: 0x001945C2
		public CutsceneItemAttribute(string category, string label, params CutsceneItemGenre[] genres)
		{
			this.subCategory = category;
			this.label = label;
			this.genres = genres;
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x001963DF File Offset: 0x001945DF
		public CutsceneItemAttribute(string category, string label, Type pairedObject, params CutsceneItemGenre[] genres)
		{
			this.subCategory = category;
			this.label = label;
			this.requiredObjectType = pairedObject;
			this.genres = genres;
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06003C73 RID: 15475 RVA: 0x00196404 File Offset: 0x00194604
		public string Category
		{
			get
			{
				return this.subCategory;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x0019640C File Offset: 0x0019460C
		public string Label
		{
			get
			{
				return this.label;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06003C75 RID: 15477 RVA: 0x00196414 File Offset: 0x00194614
		public CutsceneItemGenre[] Genres
		{
			get
			{
				return this.genres;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x0019641C File Offset: 0x0019461C
		public Type RequiredObjectType
		{
			get
			{
				return this.requiredObjectType;
			}
		}

		// Token: 0x04003AB7 RID: 15031
		private string subCategory;

		// Token: 0x04003AB8 RID: 15032
		private string label;

		// Token: 0x04003AB9 RID: 15033
		private CutsceneItemGenre[] genres;

		// Token: 0x04003ABA RID: 15034
		private Type requiredObjectType;
	}
}
