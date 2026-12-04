namespace DmmdzzAssetStudioMAUI.Core.Unity;

public class PPtr<T> where T : class
{
    public int m_FileID;
    public long m_PathID;

    public T? m_Asset;

    public void Read(EndianBinaryReader reader)
    {
        m_FileID = reader.ReadInt32();
        m_PathID = reader.ReadInt64();
    }
}
