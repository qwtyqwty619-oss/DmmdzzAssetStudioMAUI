using System.Text;

namespace DmmdzzAssetStudioMAUI.Core.Unity;

public class EndianBinaryReader : BinaryReader
{
    public bool IsBigEndian { get; set; }

    public EndianBinaryReader(Stream input, bool isBigEndian = false)
        : base(input, Encoding.UTF8, true)
    {
        IsBigEndian = isBigEndian;
    }

    public override short ReadInt16()
    {
        var data = ReadBytes(2);
        return IsBigEndian ? BitConverter.ToInt16(data.Reverse().ToArray(), 0) : BitConverter.ToInt16(data, 0);
    }

    public override ushort ReadUInt16()
    {
        var data = ReadBytes(2);
        return IsBigEndian ? BitConverter.ToUInt16(data.Reverse().ToArray(), 0) : BitConverter.ToUInt16(data, 0);
    }

    public override int ReadInt32()
    {
        var data = ReadBytes(4);
        return IsBigEndian ? BitConverter.ToInt32(data.Reverse().ToArray(), 0) : BitConverter.ToInt32(data, 0);
    }

    public override uint ReadUInt32()
    {
        var data = ReadBytes(4);
        return IsBigEndian ? BitConverter.ToUInt32(data.Reverse().ToArray(), 0) : BitConverter.ToUInt32(data, 0);
    }

    public override long ReadInt64()
    {
        var data = ReadBytes(8);
        return IsBigEndian ? BitConverter.ToInt64(data.Reverse().ToArray(), 0) : BitConverter.ToInt64(data, 0);
    }

    public override ulong ReadUInt64()
    {
        var data = ReadBytes(8);
        return IsBigEndian ? BitConverter.ToUInt64(data.Reverse().ToArray(), 0) : BitConverter.ToUInt64(data, 0);
    }

    public override float ReadSingle()
    {
        var data = ReadBytes(4);
        return IsBigEndian ? BitConverter.ToSingle(data.Reverse().ToArray(), 0) : BitConverter.ToSingle(data, 0);
    }
}
