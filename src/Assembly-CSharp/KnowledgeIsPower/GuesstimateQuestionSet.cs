namespace KnowledgeIsPower
{
	public class GuesstimateQuestionSet : global::KnowledgeIsPower.QuestionSet
	{
		public GuesstimateQuestionSet(global::KnowledgeIsPower.Round.RoundType roundType) : base(roundType)
		{
		}
		~GuesstimateQuestionSet()
		{
		}
		public void AddQuestion(global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion question)
		{
			if (question != null)
			{
				m_Questions.Add(question);
			}
		}

		public class GuesstimateQuestion : global::KnowledgeIsPower.QuestionSet.Question
		{
			public string m_MinValue = string.Empty;
			public string m_MaxValue = string.Empty;
			public string m_CorrectValue = string.Empty;
			public string m_Interval = string.Empty;
			public string m_Unit = string.Empty;
			public string m_GUQData = string.Empty;
			private int m_CurrentlyLoadingFileIndex = -1;
			private global::System.Collections.Generic.List<global::Wish.Core.ZipUtil.ZippedFileInfo> m_FileOffsets;
			public static int s_MaxResources = 4;
			public global::System.Collections.Generic.List<global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion.ResourceItem> m_ResourceList = new global::System.Collections.Generic.List<global::KnowledgeIsPower.GuesstimateQuestionSet.GuesstimateQuestion.ResourceItem>();
			public GuesstimateQuestion()
			{
			}
			public override global::System.Collections.IEnumerator LoadResourcesFromZip()
			{
				m_ResourceList.Clear();
				yield return LoadGUQData();
				yield return LoadImageList();
				yield return LoadResources();
			}
			private global::System.Collections.IEnumerator LoadGUQData()
			{
				global::System.Collections.Generic.List<string> requirementsList = new global::System.Collections.Generic.List<string>(1);
				string filename = "Guesstimate/" + m_QuestionID + ".guq.txt";
				requirementsList.Add(filename);
				m_FileOffsets = global::KnowledgeIsPower.QuestionSet.ZipCentralDirectory.GetFileInfos(requirementsList);
				yield return null;
				if (m_FileOffsets.Count == 1)
				{
					TryLoadFileUsingDiskIO(global::KnowledgeIsPower.QuestionSet.ZipCentralDirectory.s_ZipFilename, m_FileOffsets[0], m_FileOffsets[0].fileOffset, new global::Wish.Core.DiskIO.OperationFinishedDelegate(LoadGUQDataComplete));
					while (m_ResourceLoadInProgress)
					{
						yield return null;
					}
				}
			}
			private void LoadGUQDataComplete(global::Wish.Core.DiskIO.Operation op, string fileName)
			{
				s_diskIO.GetData(s_ResourceBuffer); // KIP-VERIFY: DiskIO.GetData inlined (m_working/m_eventOnWorkFinished check + Array.Copy)
				m_ResourceLoadInProgress = false;
				m_GUQData = global::System.Text.Encoding.UTF8.GetString(s_ResourceBuffer, 0, m_FileOffsets[0].fileSize);
			}
			private global::System.Collections.IEnumerator LoadImageList()
			{
				global::System.Collections.Generic.List<string> requirementsList = new global::System.Collections.Generic.List<string>(1);
				string filename = "Guesstimate/" + m_QuestionID + "_imgs.txt";
				requirementsList.Add(filename);
				m_FileOffsets = global::KnowledgeIsPower.QuestionSet.ZipCentralDirectory.GetFileInfos(requirementsList);
				yield return null;
				if (m_FileOffsets.Count == 1)
				{
					TryLoadFileUsingDiskIO(global::KnowledgeIsPower.QuestionSet.ZipCentralDirectory.s_ZipFilename, m_FileOffsets[0], m_FileOffsets[0].fileOffset, new global::Wish.Core.DiskIO.OperationFinishedDelegate(LoadImageListComplete));
					while (m_ResourceLoadInProgress)
					{
						yield return null;
					}
				}
			}
			private void LoadImageListComplete(global::Wish.Core.DiskIO.Operation op, string fileName)
			{
				s_diskIO.GetData(s_ResourceBuffer); // KIP-VERIFY: DiskIO.GetData inlined (m_working/m_eventOnWorkFinished check + Array.Copy)
				m_ResourceLoadInProgress = false;
				string text = global::System.Text.Encoding.UTF8.GetString(s_ResourceBuffer, 0, m_FileOffsets[0].fileSize);
				string[] array = text.Split(new char[2] { '\r', '\n' }, global::System.StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					ResourceItem resourceItem = new ResourceItem();
					resourceItem.m_Name = array[i];
					m_ResourceList.Add(resourceItem);
				}
			}
			private global::System.Collections.IEnumerator LoadResources()
			{
				global::System.Collections.Generic.List<string> requirementsList = new global::System.Collections.Generic.List<string>(s_MaxResources);
				for (int j = 0; j < m_ResourceList.Count; j++)
				{
					requirementsList.Add("Guesstimate/Images/" + m_ResourceList[j].m_Name + ".png");
				}
				if (requirementsList.Count != 0)
				{
					m_FileOffsets = global::KnowledgeIsPower.QuestionSet.ZipCentralDirectory.GetFileInfos(requirementsList);
					yield return null;
					if (m_FileOffsets.Count >= requirementsList.Count)
					{
						for (int i = 0; i < m_FileOffsets.Count; i++)
						{
							if (m_FileOffsets[i].fileSize < 262134)
							{
								m_CurrentlyLoadingFileIndex = i;
								TryLoadFileUsingDiskIO(global::KnowledgeIsPower.QuestionSet.ZipCentralDirectory.s_ZipFilename, m_FileOffsets[i], m_FileOffsets[i].fileOffset, new global::Wish.Core.DiskIO.OperationFinishedDelegate(LoadResourceComplete));
								while (m_ResourceLoadInProgress)
								{
									yield return null;
								}
							}
						}
					}
				}
			}
			protected override void LoadResourceComplete(global::Wish.Core.DiskIO.Operation op, string fileName)
			{
				base.LoadResourceComplete(op, fileName);
				if (m_FileOffsets[m_CurrentlyLoadingFileIndex].fileSize < 262134)
				{
					global::Wish.PG.GenericImageDataResource member = global::Wish.PG.GameResources.Instance.Factory.GetMember<global::Wish.PG.GenericImageDataResource>();
					member.SetData(s_ResourceBuffer, m_FileOffsets[m_CurrentlyLoadingFileIndex].fileSize); // KIP-VERIFY: inlined SetData (Array.Copy to Data, DataSize = size)
					int fileID = m_FileOffsets[m_CurrentlyLoadingFileIndex].fileID;
					byte[] array = new byte[16];
					string s = m_QuestionID + "_" + fileID;
					global::System.Text.Encoding.UTF8.GetBytes(s, 0, s.Length, array, 0);
					global::System.Guid guid = new global::System.Guid(array); // KIP-VERIFY: call FUN_0099fcc0 taken as Guid(byte[])
					m_ResourceList[fileID].m_GUID = guid; // KIP-VERIFY: pseudocode indexes m_ResourceList with fileID (variable reused from fileID)
					m_ResourceList[fileID].m_GenericImage = member;
					global::Wish.PG.GameResources.Instance.RegisterResource(member, guid);
					global::Wish.PG.ResourceRequirements.Instance.SetRequirement(guid, global::Wish.PG.ResourceRequirements.Requirement.Required);
				}
			}
			public override void ReleaseLoadedResources()
			{
				if (m_ResourcesLoaded)
				{
					for (int i = 0; i < m_ResourceList.Count; i++)
					{
						if (m_ResourceList[i].m_GUID != global::System.Guid.Empty)
						{
							global::Wish.PG.ResourceRequirements.Instance.SetRequirement(m_ResourceList[i].m_GUID, global::Wish.PG.ResourceRequirements.Requirement.SafeToUnload);
							global::Wish.PG.GameResources.Instance.RemoveResource(m_ResourceList[i].m_GUID);
						}
					}
					global::ResourceMessageSender.Instance.SendRequirementsMessageToAll();
					m_ResourceList.Clear();
					m_ResourcesLoaded = false;
				}
			}
			public override void DEBUG_CheckResources()
			{
			}

			public class ResourceItem : object
			{
				public string m_Name = string.Empty;
				public global::System.Guid m_GUID = global::System.Guid.Empty;
				public global::Wish.PG.GenericImageDataResource m_GenericImage;
				public ResourceItem()
				{
				}
			}
		}
	}
}
