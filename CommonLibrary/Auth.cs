using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace CommonLibrary
{
    class Auth
    {
        const string DLL_NAME = "Auth.dll";

        [DllImport(DLL_NAME, EntryPoint = "AuthKey", CallingConvention = CallingConvention.Cdecl)]
        public static extern int AuthKey(int sys);
    }
}
