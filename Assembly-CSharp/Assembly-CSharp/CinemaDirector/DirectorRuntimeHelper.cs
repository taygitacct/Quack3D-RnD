using System;
using System.Collections.Generic;
using System.Reflection;
using CinemaSuite.Common;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008AF RID: 2223
	public static class DirectorRuntimeHelper
	{
		// Token: 0x06003C5B RID: 15451 RVA: 0x00195BC2 File Offset: 0x00193DC2
		public static void WarmUp()
		{
			DirectorRuntimeHelper.GetAllSubTypes(typeof(TimelineTrack));
			DirectorRuntimeHelper.GetAllSubTypes(typeof(TimelineItem));
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x00195BE4 File Offset: 0x00193DE4
		public static List<Type> GetAllowedTrackTypes(TrackGroup trackGroup)
		{
			List<Type> list;
			if (!DirectorRuntimeHelper.allowedTrackTypesCache.TryGetValue(trackGroup.GetType(), out list))
			{
				list = DirectorRuntimeHelper.FindAllowedTrackTypes(trackGroup);
				DirectorRuntimeHelper.allowedTrackTypesCache[trackGroup.GetType()] = list;
			}
			return new List<Type>(list);
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x00195C24 File Offset: 0x00193E24
		private static List<Type> FindAllowedTrackTypes(TrackGroup trackGroup)
		{
			TimelineTrackGenre[] array = new TimelineTrackGenre[0];
			TrackGroupAttribute[] customAttributes = ReflectionHelper.GetCustomAttributes<TrackGroupAttribute>(trackGroup.GetType(), true);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				if (customAttributes[i] != null)
				{
					array = customAttributes[i].AllowedTrackGenres;
					break;
				}
			}
			Type[] allSubTypes = DirectorRuntimeHelper.GetAllSubTypes(typeof(TimelineTrack));
			List<Type> list = new List<Type>();
			for (int j = 0; j < allSubTypes.Length; j++)
			{
				TimelineTrackAttribute[] customAttributes2 = ReflectionHelper.GetCustomAttributes<TimelineTrackAttribute>(allSubTypes[j], true);
				for (int k = 0; k < customAttributes2.Length; k++)
				{
					if (customAttributes2[k] != null)
					{
						for (int l = 0; l < customAttributes2[k].TrackGenres.Length; l++)
						{
							TimelineTrackGenre timelineTrackGenre = customAttributes2[k].TrackGenres[l];
							for (int m = 0; m < array.Length; m++)
							{
								if (timelineTrackGenre == array[m])
								{
									list.Add(allSubTypes[j]);
									break;
								}
							}
						}
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x00195D10 File Offset: 0x00193F10
		public static List<Type> GetAllowedItemTypes(TimelineTrack timelineTrack)
		{
			List<Type> list;
			if (!DirectorRuntimeHelper.allowedItemTypesCache.TryGetValue(timelineTrack.GetType(), out list))
			{
				list = DirectorRuntimeHelper.FindAllowedItemTypes(timelineTrack);
				DirectorRuntimeHelper.allowedItemTypesCache[timelineTrack.GetType()] = list;
			}
			return new List<Type>(list);
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x00195D50 File Offset: 0x00193F50
		private static List<Type> FindAllowedItemTypes(TimelineTrack timelineTrack)
		{
			CutsceneItemGenre[] array = new CutsceneItemGenre[0];
			TimelineTrackAttribute[] customAttributes = ReflectionHelper.GetCustomAttributes<TimelineTrackAttribute>(timelineTrack.GetType(), true);
			for (int i = 0; i < customAttributes.Length; i++)
			{
				if (customAttributes[i] != null)
				{
					array = customAttributes[i].AllowedItemGenres;
					break;
				}
			}
			Type[] allSubTypes = DirectorRuntimeHelper.GetAllSubTypes(typeof(TimelineItem));
			List<Type> list = new List<Type>();
			for (int j = 0; j < allSubTypes.Length; j++)
			{
				CutsceneItemAttribute[] customAttributes2 = ReflectionHelper.GetCustomAttributes<CutsceneItemAttribute>(allSubTypes[j], true);
				for (int k = 0; k < customAttributes2.Length; k++)
				{
					if (customAttributes2[k] != null)
					{
						for (int l = 0; l < customAttributes2[k].Genres.Length; l++)
						{
							CutsceneItemGenre cutsceneItemGenre = customAttributes2[k].Genres[l];
							for (int m = 0; m < array.Length; m++)
							{
								if (cutsceneItemGenre == array[m])
								{
									list.Add(allSubTypes[j]);
									break;
								}
							}
						}
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x00195E3C File Offset: 0x0019403C
		private static Type[] GetAllSubTypes(Type ParentType)
		{
			object obj = DirectorRuntimeHelper.subTypesLock;
			Type[] result;
			lock (obj)
			{
				Type[] array;
				if (!DirectorRuntimeHelper.subTypesCache.TryGetValue(ParentType, out array))
				{
					array = DirectorRuntimeHelper.FindAllSubTypes(ParentType);
					DirectorRuntimeHelper.subTypesCache[ParentType] = array;
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x00195E9C File Offset: 0x0019409C
		private static Type[] FindAllSubTypes(Type ParentType)
		{
			List<Type> list = new List<Type>();
			Assembly[] assemblies = ReflectionHelper.GetAssemblies();
			int i = 0;
			while (i < assemblies.Length)
			{
				Type[] array = new Type[0];
				try
				{
					array = ReflectionHelper.GetTypes(assemblies[i]);
				}
				catch (ReflectionTypeLoadException ex)
				{
					string[] array2 = new string[6];
					array2[0] = "Cinema Director: Could not load types from assembly \"";
					int num = 1;
					Assembly assembly = assemblies[i];
					array2[num] = ((assembly != null) ? assembly.ToString() : null);
					array2[2] = "\"\n";
					array2[3] = ex.Message;
					array2[4] = "\n";
					array2[5] = ex.StackTrace;
					Debug.LogError(string.Concat(array2));
					goto IL_AB;
				}
				goto IL_77;
				IL_AB:
				i++;
				continue;
				IL_77:
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j] != null && ReflectionHelper.IsSubclassOf(array[j], ParentType))
					{
						list.Add(array[j]);
					}
				}
				goto IL_AB;
			}
			return list.ToArray();
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x00195F78 File Offset: 0x00194178
		public static List<Transform> GetAllTransformsInHierarchy(Transform parent)
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				list.AddRange(DirectorRuntimeHelper.GetAllTransformsInHierarchy(child));
				list.Add(child);
			}
			return list;
		}

		// Token: 0x04003AB0 RID: 15024
		private static readonly Dictionary<Type, List<Type>> allowedTrackTypesCache = new Dictionary<Type, List<Type>>();

		// Token: 0x04003AB1 RID: 15025
		private static readonly Dictionary<Type, List<Type>> allowedItemTypesCache = new Dictionary<Type, List<Type>>();

		// Token: 0x04003AB2 RID: 15026
		private static readonly Dictionary<Type, Type[]> subTypesCache = new Dictionary<Type, Type[]>();

		// Token: 0x04003AB3 RID: 15027
		private static readonly object subTypesLock = new object();
	}
}
