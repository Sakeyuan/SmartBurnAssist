using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CommonLibrary
{
    public class DesPassword
    {
        #region DLL接口函数定义（静态调用）

        const string DLL_NAME = "DesPasswordDll.dll";

        [DllImport(DLL_NAME, EntryPoint = "getDesPassword1", CharSet = CharSet.Ansi,CallingConvention = CallingConvention.Cdecl)]
        public static extern string getDesPassword1(string strPassword);

        #endregion

        #region 动态调用
        private IntPtr pDll;
       // [DllImport("kernel32.dll")]
        [DllImport("kernel32.dll",CallingConvention = CallingConvention.Winapi)]
        private static extern IntPtr LoadLibrary(string dllToLoad);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

        [DllImport("kernel32.dll")]
        private static extern bool FreeLibrary(IntPtr hModule);


        public delegate string Func_getDesPassword1(string strPassword);

        public Func_getDesPassword1 getDesPassword2;
        #endregion

        public IntPtr LoadDLL()
        {
            string DllFile = string.Format("{0}/DesPasswordDll.dll", Application.StartupPath);

            pDll = (IntPtr)0;

            try
            {
                pDll = LoadLibrary(DllFile);
            }
            catch
            {
                return (IntPtr)0;
            }

            if (pDll != (IntPtr)0)
            {
                try
                {
                    IntPtr pos = GetProcAddress(pDll, "getDesPassword1");
                    getDesPassword2 = (Func_getDesPassword1)Marshal.GetDelegateForFunctionPointer(pos, typeof(Func_getDesPassword1));
                    
                }
                catch
                {
                    return (IntPtr)0;
                }
            }

            return pDll;
        }

        public void FreeDLL()
        {
            if (pDll != (IntPtr)0)
                FreeLibrary(pDll);
        }

    }
}
