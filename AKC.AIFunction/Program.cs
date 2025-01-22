using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.TestAI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!IsRunningAsAdministrator() && !System.Diagnostics.Debugger.IsAttached)
            {
                // Mở thêm chương trình hiện tại
                ProcessStartInfo processStartInfo = new ProcessStartInfo(Assembly.GetEntryAssembly().CodeBase);
                // chạy proccess với quyền Administrator chạy bằng lệnh shell của window
                // ProcessStartInfo.Verb để chạy “runas administrator”
                processStartInfo.UseShellExecute = true;
                processStartInfo.Verb = "runas";
                // Chạy process đã cấp quyền
                Process.Start(processStartInfo);
                // đóng ứng dụng cũ
                Application.Exit();
                Environment.Exit(0);
            }
            else
            {
                Application.Run(new FormMain());
            }

        }
        /// <returns>True nếu có quyền Administrator</returns>
        public static bool IsRunningAsAdministrator()
        {
            // Lấy tài khoản hiện tại
            WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
            // Sử dụng hệ thống tài khoản của hệ điều hành window hiện tại
            WindowsPrincipal windowsPrincipal = new WindowsPrincipal(windowsIdentity);
            // Kiểm tra quyền quan trị "Administrator"
            return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }
}
