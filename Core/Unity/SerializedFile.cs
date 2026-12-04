namespace DmmdzzAssetStudioMAUI.Core.Unity;

public class SerializedFile
{
    public uint m_Version;
    public string m_Platform = string.Empty;
    public bool m_BigEndian;
    public long m_FileSize;
    public uint m_DataOffset;
    public uint m_HeaderSize;

    public List<SerializedFileEntry> m_Entries = new();

    public void Load(string path)
    {
        using var fs = File.OpenRead(path);
        using var reader = new EndianBinaryReader(fs);
        m_Version = reader.ReadUInt32();
        m_Platform = reader.ReadString();
        m_BigEndian = reader.ReadBoolean();
        reader.IsBigEndian = m_BigEndian;
        m_FileSize = reader.ReadInt64();
        m_DataOffset = reader.ReadUInt32();
        m_HeaderSize = reader.ReadUInt32();
    }
}

public class SerializedFileEntry
{
    public long m_PathID;
    public uint m_Offset;
    public uint m_Size;
    public uint m_TypeID;
    public int m_ClassID;
    public ushort m_ScriptTypeIndex;
}
