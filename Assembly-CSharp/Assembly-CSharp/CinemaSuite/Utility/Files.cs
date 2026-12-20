using System;
using System.IO;

namespace CinemaSuite.Utility
{
	// Token: 0x0200084E RID: 2126
	public class Files
	{
		// Token: 0x06003A58 RID: 14936 RVA: 0x001906D8 File Offset: 0x0018E8D8
		public static string GetUniqueFilename(string folder, string filename, string extension)
		{
			int num = 1;
			while (File.Exists(string.Format("{0}/{1}{2}.{3}", new object[]
			{
				folder,
				filename,
				num,
				extension
			})))
			{
				num++;
			}
			return string.Format("{0}{1}", filename, num);
		}

		// Token: 0x0400398E RID: 14734
		public const string ERROR_FORMAT_DUPLICATE_FILE_NAME = "The file {0}.{2} already exists in target folder. Saved as {1}.{2}.";
	}
}
