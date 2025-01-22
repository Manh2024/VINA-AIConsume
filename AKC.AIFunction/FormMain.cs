using AKC.UICustom;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using AKC.TestAI.Config;
using System.Diagnostics;
using System.Drawing.Imaging;
using AKC.AI;
using System.Reflection;
using System.Web.UI.WebControls;

namespace AKC.TestAI
{
    public partial class FormMain : Form
    {
        private Classification_Model classif_Model = new Classification_Model();
        private class ClassificationImageHole
        {
            public string FilePath;
            public Bitmap BmpHole;
            public string TypeName;
            public ClassificationImageHole(string filePath, Bitmap bmpHole, string type)
            {
                FilePath = filePath;
                BmpHole = bmpHole;
                TypeName = type;
            }
        }
        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load;

            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            txtInputPath.Text = AppConfig.LoadPathInput();
            txtOutputPath.Text = AppConfig.LoadPathOutput();
            toolTip1.SetToolTip(btnInputOpenFolder, "Open Input Folder");
            toolTip1.SetToolTip(btnOutputOpenFolder, "Open Output Folder");
            toolTip1.SetToolTip(btnInputSelectFolder, "Choose Input Folder");
            toolTip1.SetToolTip(btnOutputSelectFolder, "Choose Output Folder");
            txtInputPath.Focus();
        }
        private void FormMain_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
        }

        private void btnMinimizeForm_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timerDisplayMenu_Tick(object sender, EventArgs e)
        {
            lbTime.Text = DateTime.Now.ToString("yyyy.MM.dd") + "   " + DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnInputSelectFolder_Click(object sender, EventArgs e)
        {
            FolderPicker folderPicker = new FolderPicker();
            if (folderPicker.ShowDialog() == DialogResult.OK)
            {
                txtInputPath.Text = folderPicker.ResultPath;
            }
            AppConfig.SavePathInput(txtInputPath.Text);
        }

        private void btnOutputSelectFolder_Click(object sender, EventArgs e)
        {
            FolderPicker folderPicker = new FolderPicker();
            if (folderPicker.ShowDialog() == DialogResult.OK)
            {
                txtOutputPath.Text = folderPicker.ResultPath;
            }
            AppConfig.SavePathOutput(txtOutputPath.Text);
        }

        private void btnInputOpenFolder_Click(object sender, EventArgs e)
        {
            string pathFolder = txtInputPath.Text;
            if (Directory.Exists(pathFolder))
            {
                Process.Start(pathFolder);
            }
            else
            {
                MessageBox.Show("Directory does not exist: \r\n" + pathFolder);
            }
        }

        private void btnOutputOpenFolder_Click(object sender, EventArgs e)
        {
            string pathFolder = txtOutputPath.Text;
            if (Directory.Exists(pathFolder))
            {
                Process.Start(pathFolder);
            }
            else
            {
                MessageBox.Show("Directory does not exist: \r\n" + pathFolder);
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            // Check TextBox null
            if (string.IsNullOrWhiteSpace(txtInputPath.Text))
            {
                MessageBox.Show("Please Fill Input Path !");
                txtInputPath.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtOutputPath.Text))
            {
                MessageBox.Show("Please Fill Output Path !");
                txtOutputPath.Focus();
                return;
            }

            // Check Path is Valid
            if (!Directory.Exists(txtInputPath.Text))
            {
                MessageBox.Show("Input Path does not exist");
                txtInputPath.Focus();
                return;
            }
            AppConfig.SavePathInput(txtInputPath.Text);

            if (!Directory.Exists(txtOutputPath.Text))
            {
                MessageBox.Show("Output Path does not exist");
                txtOutputPath.Focus();
                return;
            }
            AppConfig.SavePathOutput(txtOutputPath.Text);

            List<ClassificationImageHole> ListClassificationImageHole = new List<ClassificationImageHole>();

            List<string> imageFilePaths = GetListImage(txtInputPath.Text);

            // Check Have Image in Input Path
            if (imageFilePaths.Count == 0)
            {
                MessageBox.Show("Input Path without image");
                txtInputPath.Focus();
                return;
            }

            SplashWaitForm.Show();
            // Read Image to BMP
            foreach (var imageFilePath in imageFilePaths)
            {
                string fullPathImageHole = Path.Combine(txtInputPath.Text, imageFilePath);
                ClassificationImageHole classificationImageHole = new ClassificationImageHole(imageFilePath,
                                                                                              new Bitmap(fullPathImageHole),
                                                                                              "");
                ListClassificationImageHole.Add(classificationImageHole);
            }

            // Inference
            string[] predict_outputs = classif_Model.prediction(ListClassificationImageHole.Select(p => p.BmpHole).ToList());

            for (int i = 0; i < predict_outputs.Length; i++)
            {
                ListClassificationImageHole[i].TypeName = predict_outputs[i];
            }

            // Save Output to Folder
            SaveClassifyImageToOutputFolder(ListClassificationImageHole);

            SplashWaitForm.Close();
            if (MessageBox.Show("Inference Complete!\r\nDo you want to open the folder?", "Information", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Process.Start(txtOutputPath.Text);
            }
        }
        private List<string> GetListImage(string folderPath)
        {
            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff" };

            List<string> imageFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                                  .Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLower()))
                                  .ToList();
            return imageFiles;
        }
        private void SaveClassifyImageToOutputFolder(List<ClassificationImageHole> ListClassificationImageHole)
        {
            // Create Catalog Folder
            foreach(var type in classif_Model.catalog)
            {
                string catologFolder = Path.Combine(txtOutputPath.Text, type);
                if (!Directory.Exists(catologFolder))
                {
                    Directory.CreateDirectory(catologFolder);
                }
            }
            foreach (var ClassificationImageHole in ListClassificationImageHole)
            {
                string TypeFolder = Path.Combine(txtOutputPath.Text, ClassificationImageHole.TypeName);

                // Save Image Hole to Type Folder
                string classifyImageHolePath = Path.Combine(TypeFolder, Path.GetFileName(ClassificationImageHole.FilePath));
                ImageFormat imageFormat = GetImageFormatFromFileName(ClassificationImageHole.FilePath);
                ClassificationImageHole.BmpHole.Save(classifyImageHolePath, imageFormat);
            }
        }
        static ImageFormat GetImageFormatFromFileName(string fileName)
        {
            // Get Extension of file
            string extension = Path.GetExtension(fileName)?.ToLower();

            if (string.IsNullOrEmpty(extension))
            {
                return null;
            }

            // Match ImageFormat with Extension 
            ImageFormat imageFormat;
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    imageFormat = ImageFormat.Jpeg;
                    break;
                case ".png":
                    imageFormat = ImageFormat.Png;
                    break;
                case ".bmp":
                    imageFormat = ImageFormat.Bmp;
                    break;
                case ".gif":
                    imageFormat = ImageFormat.Gif;
                    break;
                case ".tiff":
                    imageFormat = ImageFormat.Tiff;
                    break;
                case ".ico":
                    imageFormat = ImageFormat.Icon;
                    break;
                default:
                    return null;
            }
            return imageFormat;
        }
    }
}
