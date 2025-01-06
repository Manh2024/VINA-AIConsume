using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AKC.TestAI.Common.Tool
{
    public static class FileHelper
    {
        public static StreamReader Read(string path)
        {
            return new StreamReader(path);
        }
        public static string[] ReadAllLines(string path, bool isCompressed = false)
        {
            if (isCompressed)
            {
                return Decompress(File.ReadAllText(path));
            }
            return File.ReadAllLines(path);
        }
        public static StreamWriter Write(string path)
        {
            return new StreamWriter(path);
        }
        public static string[] Decompress(string compressedString)
        {
            byte[] decompressedBytes;
            using (var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString)))
            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);
                    decompressedBytes = decompressedStream.ToArray();
                }
            }
            return Encoding.UTF8.GetString(decompressedBytes).Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        }
        private static byte[] Decompress(byte[] compressedBytes)
        {
            byte[] decompressedBytes;
            using (var compressedStream = new MemoryStream(compressedBytes))
            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);
                    decompressedBytes = decompressedStream.ToArray();
                }
            }
            return decompressedBytes;
        }
        private static bool IsFileLocked(string path)
        {
            try
            {
                using (FileStream stream = File.OpenRead(path))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                return true;
            }
            return false;
        }
        public static void DeleteFiles(string directoryPath, string searchPattern)
        {
            try
            {
                string[] files = Directory.GetFiles(directoryPath, searchPattern, SearchOption.TopDirectoryOnly);
                foreach (string file in files)
                {
                    File.Delete(file);
                    Console.WriteLine($"Deleted file: {file}");
                }
                string[] directories = Directory.GetDirectories(directoryPath);
                foreach (string directory in directories)
                {
                    DeleteFiles(directory, searchPattern);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}
