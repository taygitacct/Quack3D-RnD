using System;

namespace PigeonCoopToolkit.Generic
{
	// Token: 0x0200082F RID: 2095
	[Serializable]
	public class VersionInformation
	{
		// Token: 0x060039A1 RID: 14753 RVA: 0x0018B577 File Offset: 0x00189777
		public VersionInformation(string name, int major, int minor, int patch)
		{
			this.Name = name;
			this.Major = major;
			this.Minor = minor;
			this.Patch = patch;
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x0018B5A4 File Offset: 0x001897A4
		public override string ToString()
		{
			return string.Format("{0} {1}.{2}.{3}", new object[]
			{
				this.Name,
				this.Major,
				this.Minor,
				this.Patch
			});
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x0018B5F4 File Offset: 0x001897F4
		public bool Match(VersionInformation other, bool looseMatch)
		{
			if (looseMatch)
			{
				return other.Name == this.Name && other.Major == this.Major && other.Minor == this.Minor;
			}
			return other.Name == this.Name && other.Major == this.Major && other.Minor == this.Minor && other.Patch == this.Patch;
		}

		// Token: 0x040038E3 RID: 14563
		public string Name;

		// Token: 0x040038E4 RID: 14564
		public int Major = 1;

		// Token: 0x040038E5 RID: 14565
		public int Minor;

		// Token: 0x040038E6 RID: 14566
		public int Patch;
	}
}
