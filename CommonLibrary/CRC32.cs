using System;
using System.Text;
using System.IO;

namespace CommonLibrary
{
    /// <summary>
    /// CRC Verification
    /// </summary>
    public class CRC32
    {
        protected readonly uint[] crc32Table;

        /// <summary>
        /// Initializes a new instance of the <see cref="CRC32"/> class.
        /// </summary>
        public CRC32()
        {
            const uint ulPolynomial = 0xEDB88320;
            uint dwCrc;
            crc32Table = new uint[256];
            int i, j;
            for (i = 0; i < 256; i++)
            {
                dwCrc = (uint)i;
                for (j = 8; j > 0; j--)
                {
                    if ((dwCrc & 1) == 1)
                        dwCrc = (dwCrc >> 1) ^ ulPolynomial;
                    else
                        dwCrc >>= 1;
                }
                crc32Table[i] = dwCrc;
            }
        }

        /// <summary>
        ///  CRC Bytes.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <returns></returns>
        public static uint ByteCRC(ref byte[] buffer)
        {
            CRC32 crc32 = new CRC32();
            return crc32.GetCRC(ref buffer);
        }

        /// <summary>
        /// String CRC
        /// </summary>
        /// <param name="sInputString">the string</param>
        /// <returns></returns>
        public static uint StringCRC(string sInputString)
        {
            byte[] buffer = Encoding.Default.GetBytes(sInputString);
            return ByteCRC(ref buffer);
        }

        /// <summary>
        /// String CRC
        /// </summary>
        /// <param name="sInputString">the string</param>
        /// <param name="encoding">the string encoding</param>
        /// <returns></returns>
        public static uint StringCRC(string sInputString, Encoding encoding)
        {
            byte[] buffer = encoding.GetBytes(sInputString);
            return ByteCRC(ref buffer);
        }

        /// <summary>
        /// File CRC
        /// </summary>
        /// <param name="sInputFilename">the input file</param>
        /// <returns></returns>
        public static uint FileCRC(string sInputFilename)
        {
            using (FileStream inFile = new System.IO.FileStream(sInputFilename, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                byte[] bInput = new byte[inFile.Length];
                inFile.Read(bInput, 0, bInput.Length);

                return ByteCRC(ref bInput);
            }
        }

        /// <summary>
        /// Stream CRC
        /// </summary>
        /// <param name="inFile">the input stream</param>
        /// <returns></returns>
        public static uint StreamCRC(Stream inFile)
        {
            try
            {
                byte[] bInput = new byte[inFile.Length];
                inFile.Read(bInput, 0, bInput.Length);
                inFile.Close();

                return ByteCRC(ref bInput);
            }
            catch (IOException)
            {
                throw;
            }
        }

        /// <summary>
        ///  CRC Bytes.
        /// </summary>
        /// <param name="buffer">The buffer.</param>
        /// <returns></returns>
        public uint GetCRC(ref byte[] buffer)
        {
            uint ulCRC = 0xFFFFFFFF;
            int len = buffer.Length;
            for (int i = 0; i < len; i++)
            {
                uint tabPtr = ulCRC & 0xFF;
                tabPtr = tabPtr ^ buffer[i];
                ulCRC = ulCRC >> 8;
                ulCRC = ulCRC ^ crc32Table[tabPtr];
            }
            return ulCRC ^ 0xFFFFFFFF;
        }
    }
}
