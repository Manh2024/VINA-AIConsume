using AKC.TestAI.Common.Tool;
using AKC.TestAI.Common;
using AKC.UICustom;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.TestAI.Config
{
    public static class AppConfig
    {
        const string pathFileConfig = @"Config\Config.ini";

        const string keyInputPath = "PathInput";
        const string keyOutputPath = "PathOutput";

        static IniFile configFile = new IniFile(pathFileConfig);

        public static void SavePathInput(string path)
        {
            configFile.Write(keyInputPath, path, keyInputPath);
        }
        public static string LoadPathInput()
        {
            return configFile.GetValue(keyInputPath, keyInputPath);
        }
        public static void SavePathOutput(string path)
        {
            configFile.Write(keyOutputPath, path, keyOutputPath);
        }
        public static string LoadPathOutput()
        {
            return configFile.GetValue(keyOutputPath, keyOutputPath);
        }
    }
}
