using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Win32;

namespace CommonLibrary
{
    public class Safe
    {
        const string DLL_NAME = "Safe.dll";
        const int RUN_DAYS = 30;    //试用天数

        private static string[] vendor_code = new string[]{
		    "HivIrOhufP+i0U2BAcjSIf2WaEuKp37fxfh3B6cULesowsovPA+f0jxufZLRhQgE79gqW8moAG1g0um6",
		    "RYBulmPbQ2wgdcBgdikiR1dNJfQpUCKsNo8jJtNRsMLTmIxqp1+9zVy3/ZFUxRYUXbeSCgqZP2ay+4Xm",
		    "Ic3s7LGst20UQOW9IpP2I0ZeUlVAZ6RLBJQkFJhEv7ytW3n5Yg9r9MODpTUsSJZd7//Vn6dzYFiJ8z+I",
		    "+PN7MDptra58lU++y04bR65hfFbgszhHR17L4tYSB5MUUj6KwLk2YPi9SYZMtHREDoY9f6F0aDJay7bo",
		    "Ajrqi2n7/xI2I5QbGDWIyYFAG8GNmiuW3RAt67//mbH48Kqzo3Z8idxt6LIR+GHvupFWyI62+CHiAoPM",
		    "ccAhph8JBTlotL5ZD1pk96/DZlldQ7UgCQaKcNbstZzsG6jPKasfKNDPU7TuT8hWLIR5m3YQUoyC5Y1w",
		    "gOJUGKywfIIYmEQ8AEa/5bcgQGyZV8vVvdvJChv96B8JyktIr+GE7S7gizuekMGoGKtTKwRe6fOH/Oyb",
		    "vNPciB1ZPwn8ctJajmV6EOFsAAUlNAlB4C63GrgCH1Qz9y2Si8CuyTSCAPKSzi0FxoKCFMbDAmbwPCYO",
		    "8HSmles+tWXNYMUSFrAhF38F0ooZxZtHP5vSozhPL+bHu1i21/E0UcjGOs+yaOy/GebxXeZt4nS+sJa1",
		    "b52mGLNAEFmRR9qre7NWS7XZujgMU2YlcssM+t/bvKTvQPbu/4ksO9UCpSUE5ITynqkY8Xg+gev8pX4A",
		    "oJMAHrysA1vmZqoPfO89RGg+TGYKPeOJDxqveAgNdAkDR7ByewG98KRNxUFDdTF39NM7rhRNFqf76V+g",
		    "ZQW+gIF9aU3+3AXfuBG+nwGlWrqhwrb+79ewU1Ag4/+lFH/JKBV4ZypjPIs="
        };

        private static string[] name = new string[3] { "R1dNJfQp", "NmiuW3RA", "NxUFDdTF" };

        [DllImport(DLL_NAME, EntryPoint = "?SafeTest@@YAHXZ", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SafeTest();

        // 运行天数验证
        public static int Auth_days()
        {
            string strPath = "SOFTWARE\\Microsoft\\Internet Explorer\\Safety\\PrivacSTS\\" + name[0];

            DateTime dt = DateTime.Now;
            long time = dt.Ticks;
            long time1 = time;
            long time2 = time;
            long ftime1 = time;
            long ftime2 = time;

            //读注册表
            RegistryKey regKey = Registry.LocalMachine;
            RegistryKey key = regKey.OpenSubKey(strPath, true);
            if (key == null)
            {
                key = regKey.CreateSubKey(strPath);
                if (key == null) return -1;
            }

            object value1 = key.GetValue("first");
            if (value1 != null) time1 = AppHelper.ToInt64(value1);
            object value2 = key.GetValue("last");
            if (value2 != null) time2 = AppHelper.ToInt64(value2);

            //读文件
            string filePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            filePath += "\\Microsoft\\Internet Explorer\\" + name[1];
            if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);

            filePath += "\\" + name[2];
            if (File.Exists(filePath))
            {
                FileStream fs = new FileStream(filePath, FileMode.Open);
                try
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    for (int i = 0; i < 13; i++) bf.Deserialize(fs);
                    ftime1 = (long)bf.Deserialize(fs);
                    for (int i = 0; i < 35; i++) bf.Deserialize(fs);
                    ftime2 = (long)bf.Deserialize(fs);
                }
                catch { }
                finally
                {
                    fs.Close();
                }
            }

            if (ftime1 != time1 || ftime2 != time2) return -5;

            if (time2 < time1) return -6;
            if ((time2 - time1) / 10000000 / 3600 / 24 > RUN_DAYS) return 0;

            //存注册表
            time2 = time;
            key.SetValue("first", time1.ToString());
            key.SetValue("last", time2.ToString());
            key.Close();

            //存文件
            ftime2 = time;
            Random rand = new Random();
            FileStream fsw = new FileStream(filePath, FileMode.Create);
            try
            {
                BinaryFormatter bf = new BinaryFormatter();
                byte[] bt = new byte[100];
                rand.NextBytes(bt);
                for (int i = 0; i < 13; i++) bf.Serialize(fsw, bt[i]);
                bf.Serialize(fsw, ftime1);
                for (int i = 0; i < 35; i++) bf.Serialize(fsw, bt[i + 13]);
                bf.Serialize(fsw, ftime2);
                for (int i = 0; i < 52; i++) bf.Serialize(fsw, bt[i + 48]);
            }
            catch { }
            finally
            {
                fsw.Close();
            }

            int runDays = (int)(RUN_DAYS - (time2 - time1) / 10000000 / 3600 / 24);
            if (runDays < 0) return 0;
            if (runDays > RUN_DAYS) return -7;

            return runDays;
        }
    }
}
