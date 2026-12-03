namespace Diligent;

// ClangSharp generates the IID_* constants with a byte[] initialiser for INTERFACE_ID.Data4, but the
// generated Data4 type is an inline array of 8 bytes. This file (outside Generated/, so that a new
// generation does not remove it) adds the missing conversion.
public partial struct INTERFACE_ID
{
    public partial struct _Data4_e__FixedBuffer
    {
        public static implicit operator _Data4_e__FixedBuffer(byte[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            var buffer = new _Data4_e__FixedBuffer();
            for (int i = 0; i < 8 && i < data.Length; i++)
                buffer[i] = data[i];
            return buffer;
        }
    }
}