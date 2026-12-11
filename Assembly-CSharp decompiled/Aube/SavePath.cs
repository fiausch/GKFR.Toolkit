using System;
using System.IO;
using UnityEngine;

namespace Aube;

[Serializable]
public class SavePath
{
	[SerializeField]
	private string m_directory;

	[SerializeField]
	private string m_extension;

	[SerializeField]
	private string m_filename;

	[NonSerialized]
	private string m_value;

	public string Directory => m_directory;

	public string Extension => m_extension;

	public string Filename => m_filename;

	public string Value => m_value ?? (m_value = Path.Combine(Directory, Filename + "." + Extension));

	public SavePath(string directory, string filename, string extension)
	{
		m_directory = directory;
		m_filename = filename;
		m_extension = extension;
	}
}
