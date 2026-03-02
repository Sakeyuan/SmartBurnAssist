using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonLibrary
{
    public class DesCrypt
    {
        const string PASSWORD_KEY = "CEPRI";
        const int PASSWORD_LEN = 23;
        const int PASSWORD_MIN_LEN = 4;

        static byte[] Key = new byte[9];
        static byte[,] Keys = new byte[16, 8];


        static byte[] alphabet_map = System.Text.Encoding.ASCII.GetBytes("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/");
        static byte[] reverse_map =
        {    
     255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
     255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255,
     255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 255, 62, 255, 255, 255, 63,
     52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 255, 255, 255, 255, 255, 255,
     255,  0,  1,  2,  3,  4,  5,  6,  7,  8,  9, 10, 11, 12, 13, 14,
     15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 255, 255, 255, 255, 255,
     255, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40,
     41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 255, 255, 255, 255, 255
        };

        static UInt32 base64_encode(byte[] text, UInt32 text_len, byte[] encode)
        {
            UInt32 i, j;
            for (i = 0, j = 0; i + 3 <= text_len; i += 3)
            {
                encode[j++] = alphabet_map[text[i] >> 2];                             //取出第一个字符的前6位并找出对应的结果字符
                encode[j++] = alphabet_map[((text[i] << 4) & 0x30) | (text[i + 1] >> 4)];     //将第一个字符的后2位与第二个字符的前4位进行组合并找到对应的结果字符
                encode[j++] = alphabet_map[((text[i + 1] << 2) & 0x3c) | (text[i + 2] >> 6)];   //将第二个字符的后4位与第三个字符的前2位组合并找出对应的结果字符
                encode[j++] = alphabet_map[text[i + 2] & 0x3f];                         //取出第三个字符的后6位并找出结果字符
            }

            if (i < text_len)
            {
                UInt32 tail = text_len - i;
                if (tail == 1)
                {
                    encode[j++] = alphabet_map[text[i] >> 2];
                    encode[j++] = alphabet_map[(text[i] << 4) & 0x30];
                    encode[j++] = (byte)'=';
                    encode[j++] = (byte)'=';
                }
                else //tail==2
                {
                    encode[j++] = alphabet_map[text[i] >> 2];
                    encode[j++] = alphabet_map[((text[i] << 4) & 0x30) | (text[i + 1] >> 4)];
                    encode[j++] = alphabet_map[(text[i + 1] << 2) & 0x3c];
                    encode[j++] = (byte)'=';
                }
            }
            return j;
        }

        static UInt32 base64_decode(byte[] code, UInt32 code_len, byte[] plain)
        {
            //assert((code_len&0x03) == 0);  //如果它的条件返回错误，则终止程序执行。4的倍数。

            UInt32 i, j = 0;
            byte[] quad = new byte[4];
            for (i = 0; i < code_len; i += 4)
            {
                for (UInt32 k = 0; k < 4; k++)
                {
                    quad[k] = reverse_map[code[i + k]];//分组，每组四个分别依次转换为base64表内的十进制数
                }

                //assert(quad[0]<64 && quad[1]<64);

                plain[j++] = (byte)((quad[0] << 2) | (quad[1] >> 4)); //取出第一个字符对应base64表的十进制数的前6位与第二个字符对应base64表的十进制数的前2位进行组合

                if (quad[2] >= 64)
                    break;
                else if (quad[3] >= 64)
                {
                    plain[j++] = (byte)((quad[1] << 4) | (quad[2] >> 2)); //取出第二个字符对应base64表的十进制数的后4位与第三个字符对应base64表的十进制数的前4位进行组合
                    break;
                }
                else
                {
                    plain[j++] = (byte)((quad[1] << 4) | (quad[2] >> 2));
                    plain[j++] = (byte)((quad[2] << 6) | quad[3]);//取出第三个字符对应base64表的十进制数的后2位与第4个字符进行组合
                }
            }
            return j;
        }
        ///////////////////////////////////////////////////////////

        static byte[] InitialTr = {
	58, 50, 42, 34, 26, 18, 10, 2,
	60, 52, 44, 36, 28, 20, 12, 4,
	62, 54, 46, 38, 30, 22, 14, 6,
	64, 56, 48, 40, 32, 24, 16, 8,
	57, 49, 41, 33, 25, 17,  9, 1,
	59, 51, 43, 35, 27, 19, 11, 3,
	61, 53, 45, 37, 29, 21, 13, 5,
	63, 55, 47, 39, 31, 23, 15, 7
	};

        static byte[] FinalTr = {
	40, 8, 48, 16, 56, 24, 64, 32,
	39, 7, 47, 15, 55, 23, 63, 31,
	38, 6, 46, 14, 54, 22, 62, 30,
	37, 5, 45, 13, 53, 21, 61, 29,
	36, 4, 44, 12, 52, 20, 60, 28,
	35, 3, 43, 11, 51, 19, 59, 27,
	34, 2, 42, 10, 50, 18, 58, 26,
	33, 1, 41,  9, 49, 17, 57, 25
	};

        static byte[] KeyTr1 = {
	57, 49, 41, 33, 25, 17,  9, 1,
	58, 50, 42, 34, 26, 18, 10, 2,
	59, 51, 43, 35, 27, 19, 11, 3,
	60, 52, 44, 36, 63, 55, 47, 39,
	31, 23, 15,  7, 62, 54, 46, 38,
	30, 22, 14,  6, 61, 53, 45, 37,
	29, 21, 13,  5, 28, 20, 12, 4
	};

        static byte[] KeyTr2 = {
	14, 17, 11, 24,  1,  5,  3, 28,
	15,  6, 21, 10, 23, 19, 12,  4,
	26,  8, 16,  7, 27, 20, 13,  2,
	41, 52, 31, 37, 47, 55, 30, 40,
	51, 45, 33, 48, 44, 49, 39, 56,
	34, 53, 46, 42, 50, 36, 29, 32
	};

        static byte[] etr = {
	32,  1,  2,  3,  4,  5,  4,  5,
	 6,  7,  8,  9,  8,  9, 10, 11,
	12, 13, 12, 13, 14, 15, 16, 17,
	16, 17, 18, 19, 20, 21, 20, 21,
	22, 23, 24, 25, 24, 25, 26, 27,
	28, 29, 28, 29, 30, 31, 32,  1
	};

        static byte[] ptr = {
	16,  7, 20, 21, 29, 12, 28, 17,
	 1, 15, 23, 26,  5, 18, 31, 10,
	 2,  8, 24, 14, 32, 27,  3,  9,
	19, 13, 30,  6, 22, 11,  4, 25
	};

        static byte[] s = {
	0xe4, 0xd1, 0x2f, 0xb8,
	0x3a, 0x6c, 0x59, 0x07,
	0x0f, 0x74, 0xe2, 0xd1,
	0xa6, 0xcb, 0x95, 0x38,
	0x41, 0xe8, 0xd6, 0x2b,
	0xfc, 0x97, 0x3a, 0x50,
	0xfc, 0x82, 0x49, 0x17,
	0x5b, 0x3e, 0xa0, 0x6d,

	0xf1, 0x8e, 0x6b, 0x34,
	0x97, 0x2d, 0xc0, 0x5a,
	0x3d, 0x47, 0xf2, 0x8e,
	0xc0, 0x1a, 0x69, 0xb5,
	0x0e, 0x7b, 0xa4, 0xd1,
	0x58, 0xc6, 0x93, 0x2f,
	0xd8, 0xa1, 0x3f, 0x42,
	0xb6, 0x7c, 0x05, 0xe9,

	0xa0, 0x9e, 0x63, 0xf5,
	0x1d, 0xc7, 0xb4, 0x28,
	0xd7, 0x09, 0x34, 0x6a,
	0x28, 0x5e, 0xcb, 0xf1,
	0xd6, 0x49, 0x8f, 0x30,
	0xb1, 0x2c, 0x5a, 0xe7,
	0x1a, 0xd0, 0x69, 0x87,
	0x4f, 0xe3, 0xb5, 0x2c,

	0x7d, 0xe3, 0x06, 0x9a,
	0x12, 0x85, 0xbc, 0x4f,
	0xd8, 0xb5, 0x6f, 0x03,
	0x47, 0x2c, 0x1a, 0xe9,
	0xa6, 0x90, 0xcb, 0x7d,
	0xf1, 0x3e, 0x52, 0x84,
	0x3f, 0x06, 0xa1, 0xd8,
	0x94, 0x5b, 0xc7, 0x2e,

	0x2c, 0x41, 0x7a, 0xb6,
	0x85, 0x3f, 0xd0, 0xe9,
	0xeb, 0x2c, 0x47, 0xd1,
	0x50, 0xfa, 0x39, 0x86,
	0x42, 0x1b, 0xad, 0x78,
	0xf9, 0xc5, 0x63, 0x0e,
	0xb8, 0xc7, 0x1e, 0x2d,
	0x6f, 0x09, 0xa4, 0x53,

	0xc1, 0xaf, 0x92, 0x68,
	0x0d, 0x34, 0xe7, 0x5b,
	0xaf, 0x42, 0x7c, 0x95,
	0x61, 0xde, 0x0b, 0x38,
	0x9e, 0xf5, 0x28, 0xc3,
	0x70, 0x4a, 0x1d, 0xb6,
	0x43, 0x2c, 0x95, 0xfa,
	0xbe, 0x17, 0x60, 0x8d,

	0x4b, 0x2e, 0xf0, 0x8d,
	0x3c, 0x97, 0x5a, 0x61,
	0xd0, 0xb7, 0x49, 0x1a,
	0xe3, 0x5c, 0x2f, 0x86,
	0x14, 0xbd, 0xc3, 0x7e,
	0xaf, 0x68, 0x05, 0x92,
	0x6b, 0xd8, 0x14, 0xa7,
	0x95, 0x0f, 0xe2, 0x3c,

	0xd2, 0x84, 0x6f, 0xb1,
	0xa9, 0x3e, 0x50, 0xc7,
	0x1f, 0xd8, 0xa3, 0x74,
	0xc5, 0x6b, 0x0e, 0x92,
	0x7b, 0x41, 0x9c, 0xe2,
	0x06, 0xad, 0xf3, 0x58,
	0x21, 0xe7, 0x4a, 0x8d,
	0xfc, 0x90, 0x35, 0x6b
	};

        static byte[] rots = { 1, 1, 2, 2, 2, 2, 2, 2, 1, 2, 2, 2, 2, 2, 2, 1 };
        static byte[] mask = { 0x80, 0x40, 0x20, 0x10, 0x08, 0x04, 0x02, 0x01 };



        static void Transpose(byte[] data, byte[] t, int n)
        {
            int i;
            byte[] x = new byte[8];

            for (i = 0; i < 8; i++)
            {
                x[i] = data[i];
                data[i] = 0;
            }

            for (i = 0; i < n; i++)
                data[i / 8] |= ((x[(t[i] - 1) / 8] & mask[(t[i] - 1) % 8]) != 0) ? mask[i % 8] : (byte)0;
        }

        static void Rotate(byte[] data)
        {
            int i;
            byte[] x = new byte[8];

            for (i = 0; i < 8; i++)
            {
                x[i] = data[i];
                data[i] = 0;
            }

            for (i = 0; i < 55; i++)
            {
                if (i != 27)
                    data[i / 8] |= ((x[(i + 1) / 8] & mask[(i + 1) % 8]) != 0) ? mask[i % 8] : (byte)0;
            }

            data[3] |= (byte)(((x[0] & 0x80) >> 3) & 0x10);
            data[6] |= (byte)(((x[3] & 0x08) >> 3) & 0x01);
        }

        static void InitKeys(byte[] key0)
        {
            int i, j;
            byte[] key = new byte[8];

            for (i = 0; i < 8; i++)
                key[i] = key0[i];

            Transpose(key, KeyTr1, 56);
            for (i = 0; i < 16; i++)
            {
                for (j = 0; j < rots[i]; j++)
                    Rotate(key);

                Transpose(key, KeyTr2, 48);
                for (j = 0; j < 6; j++)
                    Keys[i, j] = key[j];
            }
        }

        static void f(byte[,] key, byte[] a, byte[] x, int row)
        {
            int i, k, r;
            byte[] e = new byte[8];

            for (i = 0; i < 4; i++)
            {
                e[i] = a[i];
                x[i] = 0;
            }

            Transpose(e, etr, 48);
            for (i = 0; i < 6; i++)
                e[i] ^= key[row, i];

            for (k = 0; k < 8; k++)
            {
                r = 0;
                r += (byte)((e[(6 * k + 0) / 8] & mask[(6 * k + 0) % 8]) != 0 ? 32 : 0);
                r += (byte)((e[(6 * k + 1) / 8] & mask[(6 * k + 1) % 8]) != 0 ? 8 : 0);
                r += (byte)((e[(6 * k + 2) / 8] & mask[(6 * k + 2) % 8]) != 0 ? 4 : 0);
                r += (byte)((e[(6 * k + 3) / 8] & mask[(6 * k + 3) % 8]) != 0 ? 2 : 0);
                r += (byte)((e[(6 * k + 4) / 8] & mask[(6 * k + 4) % 8]) != 0 ? 1 : 0);
                r += (byte)((e[(6 * k + 5) / 8] & mask[(6 * k + 5) % 8]) != 0 ? 16 : 0);

                x[k / 2] <<= 4;
                if (0 == r % 2)
                    x[k / 2] |= (byte)((s[k * 32 + r / 2] >> 4) & 0x0f);
                else
                    x[k / 2] |= (byte)(s[k * 32 + r / 2] & 0x0f);
            }

            Transpose(x, ptr, 32);
        }

        static void _des(byte[] plaintext, byte[] sipherText, byte flag, int index, int indexSipher)
        {
            int i, j, k;
            byte[] a = new byte[8];
            byte[] b = new byte[8];
            byte[] x = new byte[8];
            //[ 8 ], b[ 8 ], x[ 8 ];

            for (i = 0; i < 8; i++)
                a[i] = plaintext[i + index];

            Transpose(a, InitialTr, 64);
            for (i = 0; i < 16; i++)
            {
                for (j = 0; j < 8; j++)
                    b[j] = a[j];

                for (j = 0; j < 4; j++)
                    a[j] = b[j + 4];

                k = (0 == flag) ? i : (15 - i);
                f(Keys, a, x, k);

                for (j = 0; j < 4; j++)
                    b[j] ^= x[j];

                if (i < 15)
                {
                    for (j = 0; j < 4; j++)
                    {
                        a[j] = b[j + 4];
                        a[j + 4] = b[j];
                    }
                }
                else
                {
                    for (j = 0; j < 8; j++)
                        a[j] = b[j];
                }
            }

            Transpose(a, FinalTr, 64);
            for (i = 0; i < 8; i++)
                sipherText[i + index + indexSipher] = a[i];
        }

        static void SetKey(byte[] key)
        {
            int i;
            if (null == key)
            {
                return;
            }

            for (i = 0; i < key.Length; i++)
                Key[i] = key[i];

            Key[8] = 0;
            InitKeys(Key);
        }

        static byte[] GetKey()
        {
            return Key;
        }

        static int Des(byte[] plaintext, byte[] sipherText, UInt16 count, byte flag, int indexSipher)
        {
            if (null == plaintext || null == sipherText || (0 != count % 8))
            {
                return 0;
            }

            int index = 0;

            while (count != 0)
            {
                count -= 8;
                _des(plaintext, sipherText, flag, index, indexSipher);

                index += 8;

                //plaintext += 8;
                //sipherText += 8;



            }

            return 1;
        }

        public static string getDesPassword(string strPassword)
        {
            string strTemp = strPassword;

            byte[] chTemp = new byte[2 * (PASSWORD_LEN + 1)];
            byte[] chRet = new byte[PASSWORD_LEN + 1];

            int i = 0;
            for (i = 0; i < 2 * (PASSWORD_LEN + 1); i++)
                chTemp[i] = 0;

            for (i = 0; i < (PASSWORD_LEN + 1); i++)
                chRet[i] = 0;

            byte [] byT1 = System.Text.Encoding.ASCII.GetBytes(strTemp);
            int count = (byT1.Length > chTemp.Length ? chTemp.Length : byT1.Length);
            Array.Copy(byT1, chTemp, count);

            //for (i = 0; i < strTemp.length(); i++)
            //{
            //    chTemp[i] = strTemp[i];
            //}

            SetKey(System.Text.Encoding.ASCII.GetBytes(PASSWORD_KEY));

            Des(chTemp, chTemp , (PASSWORD_LEN + 1), 1,PASSWORD_LEN + 1);

            for (i = 0; i < PASSWORD_LEN; i++)
                chRet[i] = chTemp[PASSWORD_LEN + 1 + i];


            byte[] chCh = new byte[256];
            for (int kk = 0; kk < chCh.Length; kk++)
            {
                chCh[kk] = 0;
            }

            //memset(&chCh,0,256);

            byte[] text = chRet;
            UInt32 text_len = (UInt32)System.Text.Encoding.ASCII.GetString(text).TrimEnd('\0').Length;
            byte[] buffer = new byte[1024];
            byte[] buffer2 = new byte[4096];
            UInt32 size = base64_encode(text, text_len, buffer2);
            buffer2[size] = 0;


            return System.Text.Encoding.ASCII.GetString(buffer2).TrimEnd('\0');
        }

    }
}
