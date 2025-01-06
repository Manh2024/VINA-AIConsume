namespace AKC.TestAI
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.timerDisplayMenu = new System.Windows.Forms.Timer(this.components);
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lbTime = new System.Windows.Forms.Label();
            this.btnCloseForm = new AKC.UICustom.ButtonCustom();
            this.btnMinimizeForm = new AKC.UICustom.ButtonCustom();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnOutputOpenFolder = new AKC.UICustom.ButtonCustom();
            this.btnOutputSelectFolder = new AKC.UICustom.ButtonCustom();
            this.txtOutputPath = new System.Windows.Forms.TextBox();
            this.OUTPUT_PATH = new System.Windows.Forms.Label();
            this.btnInputOpenFolder = new AKC.UICustom.ButtonCustom();
            this.btnInputSelectFolder = new AKC.UICustom.ButtonCustom();
            this.txtInputPath = new System.Windows.Forms.TextBox();
            this.INPUT_PATH = new System.Windows.Forms.Label();
            this.btnRun = new AKC.UICustom.ButtonCustom();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.panelDesktop.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerDisplayMenu
            // 
            this.timerDisplayMenu.Enabled = true;
            this.timerDisplayMenu.Interval = 500;
            this.timerDisplayMenu.Tick += new System.EventHandler(this.timerDisplayMenu_Tick);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelHeader.Controls.Add(this.lbTime);
            this.panelHeader.Controls.Add(this.btnCloseForm);
            this.panelHeader.Controls.Add(this.btnMinimizeForm);
            this.panelHeader.Controls.Add(this.pbLogo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.ForeColor = System.Drawing.Color.White;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(584, 42);
            this.panelHeader.TabIndex = 0;
            // 
            // lbTime
            // 
            this.lbTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbTime.AutoSize = true;
            this.lbTime.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTime.ForeColor = System.Drawing.Color.Azure;
            this.lbTime.Location = new System.Drawing.Point(228, 12);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(42, 18);
            this.lbTime.TabIndex = 4;
            this.lbTime.Text = "Time";
            this.lbTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCloseForm
            // 
            this.btnCloseForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseForm.AutoIconColor = false;
            this.btnCloseForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnCloseForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnCloseForm.BorderColor = System.Drawing.Color.Turquoise;
            this.btnCloseForm.BorderRadius = 0;
            this.btnCloseForm.BorderSize = 0;
            this.btnCloseForm.Checked = false;
            this.btnCloseForm.FlatAppearance.BorderSize = 0;
            this.btnCloseForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCloseForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCloseForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseForm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.HideText = false;
            this.btnCloseForm.IconChar = FontAwesome.Sharp.IconChar.Close;
            this.btnCloseForm.IconColor = System.Drawing.Color.White;
            this.btnCloseForm.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnCloseForm.IconSize = 17;
            this.btnCloseForm.IsUseThemeColor = false;
            this.btnCloseForm.Location = new System.Drawing.Point(551, 6);
            this.btnCloseForm.Name = "btnCloseForm";
            this.btnCloseForm.Size = new System.Drawing.Size(30, 24);
            this.btnCloseForm.TabIndex = 2;
            this.btnCloseForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnCloseForm.Theme = AKC.UICustom.Theme.Dark;
            this.btnCloseForm.UseVisualStyleBackColor = true;
            this.btnCloseForm.Click += new System.EventHandler(this.btnCloseForm_Click);
            // 
            // btnMinimizeForm
            // 
            this.btnMinimizeForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimizeForm.AutoIconColor = false;
            this.btnMinimizeForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnMinimizeForm.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.btnMinimizeForm.BorderColor = System.Drawing.Color.Turquoise;
            this.btnMinimizeForm.BorderRadius = 0;
            this.btnMinimizeForm.BorderSize = 0;
            this.btnMinimizeForm.Checked = false;
            this.btnMinimizeForm.FlatAppearance.BorderSize = 0;
            this.btnMinimizeForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnMinimizeForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnMinimizeForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimizeForm.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnMinimizeForm.HideText = false;
            this.btnMinimizeForm.IconChar = FontAwesome.Sharp.IconChar.Subtract;
            this.btnMinimizeForm.IconColor = System.Drawing.Color.White;
            this.btnMinimizeForm.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMinimizeForm.IconSize = 15;
            this.btnMinimizeForm.IsUseThemeColor = false;
            this.btnMinimizeForm.Location = new System.Drawing.Point(518, 6);
            this.btnMinimizeForm.Name = "btnMinimizeForm";
            this.btnMinimizeForm.Size = new System.Drawing.Size(30, 24);
            this.btnMinimizeForm.TabIndex = 1;
            this.btnMinimizeForm.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnMinimizeForm.Theme = AKC.UICustom.Theme.Dark;
            this.btnMinimizeForm.UseVisualStyleBackColor = true;
            this.btnMinimizeForm.Click += new System.EventHandler(this.btnMinimizeForm_Click);
            // 
            // pbLogo
            // 
            this.pbLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.pbLogo.Image = global::AKC.TestAI.Properties.Resources.img_logo;
            this.pbLogo.Location = new System.Drawing.Point(0, 0);
            this.pbLogo.Margin = new System.Windows.Forms.Padding(4);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(158, 42);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 0;
            this.pbLogo.TabStop = false;
            // 
            // panelDesktop
            // 
            this.panelDesktop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(21)))), ((int)(((byte)(32)))));
            this.panelDesktop.Controls.Add(this.btnOutputOpenFolder);
            this.panelDesktop.Controls.Add(this.btnOutputSelectFolder);
            this.panelDesktop.Controls.Add(this.txtOutputPath);
            this.panelDesktop.Controls.Add(this.OUTPUT_PATH);
            this.panelDesktop.Controls.Add(this.btnInputOpenFolder);
            this.panelDesktop.Controls.Add(this.btnInputSelectFolder);
            this.panelDesktop.Controls.Add(this.txtInputPath);
            this.panelDesktop.Controls.Add(this.INPUT_PATH);
            this.panelDesktop.Controls.Add(this.btnRun);
            this.panelDesktop.Controls.Add(this.label4);
            this.panelDesktop.Controls.Add(this.label1);
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.Location = new System.Drawing.Point(0, 42);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(584, 419);
            this.panelDesktop.TabIndex = 2;
            // 
            // btnOutputOpenFolder
            // 
            this.btnOutputOpenFolder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOutputOpenFolder.AutoIconColor = false;
            this.btnOutputOpenFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnOutputOpenFolder.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnOutputOpenFolder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnOutputOpenFolder.BorderRadius = 0;
            this.btnOutputOpenFolder.BorderSize = 1;
            this.btnOutputOpenFolder.Checked = false;
            this.btnOutputOpenFolder.FlatAppearance.BorderSize = 0;
            this.btnOutputOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutputOpenFolder.ForeColor = System.Drawing.Color.Silver;
            this.btnOutputOpenFolder.HideText = false;
            this.btnOutputOpenFolder.IconChar = FontAwesome.Sharp.IconChar.FolderOpen;
            this.btnOutputOpenFolder.IconColor = System.Drawing.Color.DarkKhaki;
            this.btnOutputOpenFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnOutputOpenFolder.IconSize = 25;
            this.btnOutputOpenFolder.IsUseThemeColor = false;
            this.btnOutputOpenFolder.Location = new System.Drawing.Point(486, 252);
            this.btnOutputOpenFolder.Name = "btnOutputOpenFolder";
            this.btnOutputOpenFolder.Size = new System.Drawing.Size(39, 25);
            this.btnOutputOpenFolder.TabIndex = 33;
            this.btnOutputOpenFolder.TextColor = System.Drawing.Color.Silver;
            this.btnOutputOpenFolder.Theme = AKC.UICustom.Theme.Dark;
            this.btnOutputOpenFolder.UseVisualStyleBackColor = false;
            this.btnOutputOpenFolder.Click += new System.EventHandler(this.btnOutputOpenFolder_Click);
            // 
            // btnOutputSelectFolder
            // 
            this.btnOutputSelectFolder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnOutputSelectFolder.AutoIconColor = false;
            this.btnOutputSelectFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnOutputSelectFolder.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnOutputSelectFolder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnOutputSelectFolder.BorderRadius = 0;
            this.btnOutputSelectFolder.BorderSize = 1;
            this.btnOutputSelectFolder.Checked = false;
            this.btnOutputSelectFolder.FlatAppearance.BorderSize = 0;
            this.btnOutputSelectFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOutputSelectFolder.ForeColor = System.Drawing.Color.Silver;
            this.btnOutputSelectFolder.HideText = false;
            this.btnOutputSelectFolder.IconChar = FontAwesome.Sharp.IconChar.FolderCog;
            this.btnOutputSelectFolder.IconColor = System.Drawing.Color.Goldenrod;
            this.btnOutputSelectFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnOutputSelectFolder.IconSize = 25;
            this.btnOutputSelectFolder.IsUseThemeColor = false;
            this.btnOutputSelectFolder.Location = new System.Drawing.Point(441, 252);
            this.btnOutputSelectFolder.Name = "btnOutputSelectFolder";
            this.btnOutputSelectFolder.Size = new System.Drawing.Size(39, 25);
            this.btnOutputSelectFolder.TabIndex = 31;
            this.btnOutputSelectFolder.TextColor = System.Drawing.Color.Silver;
            this.btnOutputSelectFolder.Theme = AKC.UICustom.Theme.Dark;
            this.btnOutputSelectFolder.UseVisualStyleBackColor = false;
            this.btnOutputSelectFolder.Click += new System.EventHandler(this.btnOutputSelectFolder_Click);
            // 
            // txtOutputPath
            // 
            this.txtOutputPath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtOutputPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.txtOutputPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOutputPath.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOutputPath.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtOutputPath.Location = new System.Drawing.Point(133, 252);
            this.txtOutputPath.Margin = new System.Windows.Forms.Padding(4);
            this.txtOutputPath.Name = "txtOutputPath";
            this.txtOutputPath.Size = new System.Drawing.Size(301, 25);
            this.txtOutputPath.TabIndex = 24;
            // 
            // OUTPUT_PATH
            // 
            this.OUTPUT_PATH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.OUTPUT_PATH.AutoSize = true;
            this.OUTPUT_PATH.BackColor = System.Drawing.Color.Transparent;
            this.OUTPUT_PATH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OUTPUT_PATH.ForeColor = System.Drawing.Color.Silver;
            this.OUTPUT_PATH.Location = new System.Drawing.Point(50, 254);
            this.OUTPUT_PATH.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.OUTPUT_PATH.Name = "OUTPUT_PATH";
            this.OUTPUT_PATH.Size = new System.Drawing.Size(80, 17);
            this.OUTPUT_PATH.TabIndex = 26;
            this.OUTPUT_PATH.Text = "Output Path:";
            // 
            // btnInputOpenFolder
            // 
            this.btnInputOpenFolder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInputOpenFolder.AutoIconColor = false;
            this.btnInputOpenFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnInputOpenFolder.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnInputOpenFolder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnInputOpenFolder.BorderRadius = 0;
            this.btnInputOpenFolder.BorderSize = 1;
            this.btnInputOpenFolder.Checked = false;
            this.btnInputOpenFolder.FlatAppearance.BorderSize = 0;
            this.btnInputOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInputOpenFolder.ForeColor = System.Drawing.Color.Silver;
            this.btnInputOpenFolder.HideText = false;
            this.btnInputOpenFolder.IconChar = FontAwesome.Sharp.IconChar.FolderOpen;
            this.btnInputOpenFolder.IconColor = System.Drawing.Color.DarkKhaki;
            this.btnInputOpenFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnInputOpenFolder.IconSize = 25;
            this.btnInputOpenFolder.IsUseThemeColor = false;
            this.btnInputOpenFolder.Location = new System.Drawing.Point(486, 193);
            this.btnInputOpenFolder.Name = "btnInputOpenFolder";
            this.btnInputOpenFolder.Size = new System.Drawing.Size(39, 25);
            this.btnInputOpenFolder.TabIndex = 32;
            this.btnInputOpenFolder.TextColor = System.Drawing.Color.Silver;
            this.btnInputOpenFolder.Theme = AKC.UICustom.Theme.Dark;
            this.btnInputOpenFolder.UseVisualStyleBackColor = false;
            this.btnInputOpenFolder.Click += new System.EventHandler(this.btnInputOpenFolder_Click);
            // 
            // btnInputSelectFolder
            // 
            this.btnInputSelectFolder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnInputSelectFolder.AutoIconColor = false;
            this.btnInputSelectFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnInputSelectFolder.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnInputSelectFolder.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(61)))), ((int)(((byte)(158)))));
            this.btnInputSelectFolder.BorderRadius = 0;
            this.btnInputSelectFolder.BorderSize = 1;
            this.btnInputSelectFolder.Checked = false;
            this.btnInputSelectFolder.FlatAppearance.BorderSize = 0;
            this.btnInputSelectFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInputSelectFolder.ForeColor = System.Drawing.Color.Silver;
            this.btnInputSelectFolder.HideText = false;
            this.btnInputSelectFolder.IconChar = FontAwesome.Sharp.IconChar.FolderCog;
            this.btnInputSelectFolder.IconColor = System.Drawing.Color.Goldenrod;
            this.btnInputSelectFolder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnInputSelectFolder.IconSize = 25;
            this.btnInputSelectFolder.IsUseThemeColor = false;
            this.btnInputSelectFolder.Location = new System.Drawing.Point(441, 193);
            this.btnInputSelectFolder.Name = "btnInputSelectFolder";
            this.btnInputSelectFolder.Size = new System.Drawing.Size(39, 25);
            this.btnInputSelectFolder.TabIndex = 30;
            this.btnInputSelectFolder.TextColor = System.Drawing.Color.Silver;
            this.btnInputSelectFolder.Theme = AKC.UICustom.Theme.Dark;
            this.btnInputSelectFolder.UseVisualStyleBackColor = false;
            this.btnInputSelectFolder.Click += new System.EventHandler(this.btnInputSelectFolder_Click);
            // 
            // txtInputPath
            // 
            this.txtInputPath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtInputPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.txtInputPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInputPath.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInputPath.ForeColor = System.Drawing.Color.GhostWhite;
            this.txtInputPath.Location = new System.Drawing.Point(133, 193);
            this.txtInputPath.Margin = new System.Windows.Forms.Padding(4);
            this.txtInputPath.Name = "txtInputPath";
            this.txtInputPath.Size = new System.Drawing.Size(301, 25);
            this.txtInputPath.TabIndex = 23;
            // 
            // INPUT_PATH
            // 
            this.INPUT_PATH.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.INPUT_PATH.AutoSize = true;
            this.INPUT_PATH.BackColor = System.Drawing.Color.Transparent;
            this.INPUT_PATH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.INPUT_PATH.ForeColor = System.Drawing.Color.Silver;
            this.INPUT_PATH.Location = new System.Drawing.Point(61, 195);
            this.INPUT_PATH.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.INPUT_PATH.Name = "INPUT_PATH";
            this.INPUT_PATH.Size = new System.Drawing.Size(69, 17);
            this.INPUT_PATH.TabIndex = 27;
            this.INPUT_PATH.Text = "Input Path:";
            // 
            // btnRun
            // 
            this.btnRun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRun.AutoIconColor = false;
            this.btnRun.BackColor = System.Drawing.Color.Transparent;
            this.btnRun.BackgroundColor = System.Drawing.Color.Transparent;
            this.btnRun.BorderColor = System.Drawing.Color.DimGray;
            this.btnRun.BorderRadius = 8;
            this.btnRun.BorderSize = 1;
            this.btnRun.Checked = false;
            this.btnRun.FlatAppearance.BorderSize = 0;
            this.btnRun.FlatAppearance.MouseDownBackColor = System.Drawing.Color.SlateBlue;
            this.btnRun.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRun.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnRun.HideText = false;
            this.btnRun.IconChar = FontAwesome.Sharp.IconChar.Gears;
            this.btnRun.IconColor = System.Drawing.SystemColors.Highlight;
            this.btnRun.IconFont = FontAwesome.Sharp.IconFont.Solid;
            this.btnRun.IconSize = 30;
            this.btnRun.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRun.IsUseThemeColor = false;
            this.btnRun.Location = new System.Drawing.Point(220, 316);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(128, 40);
            this.btnRun.TabIndex = 29;
            this.btnRun.Text = "Run";
            this.btnRun.TextColor = System.Drawing.SystemColors.Highlight;
            this.btnRun.Theme = AKC.UICustom.Theme.Dark;
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Emoji", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label4.Location = new System.Drawing.Point(212, 103);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(160, 43);
            this.label4.TabIndex = 28;
            this.label4.Text = "Inference";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Segoe UI Emoji", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(181, 44);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 43);
            this.label1.TabIndex = 25;
            this.label1.Text = "AI FUNCTION";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(600, 500);
            this.MinimumSize = new System.Drawing.Size(600, 500);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.panelDesktop.ResumeLayout(false);
            this.panelDesktop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.PictureBox pbLogo;
        private AKC.UICustom.ButtonCustom btnMinimizeForm;
        private AKC.UICustom.ButtonCustom btnCloseForm;
        private System.Windows.Forms.Label lbTime;
        private System.Windows.Forms.Timer timerDisplayMenu;
        private System.Windows.Forms.Panel panelDesktop;
        private UICustom.ButtonCustom btnOutputOpenFolder;
        private UICustom.ButtonCustom btnOutputSelectFolder;
        private System.Windows.Forms.TextBox txtOutputPath;
        private System.Windows.Forms.Label OUTPUT_PATH;
        private UICustom.ButtonCustom btnInputOpenFolder;
        private UICustom.ButtonCustom btnInputSelectFolder;
        private System.Windows.Forms.TextBox txtInputPath;
        private System.Windows.Forms.Label INPUT_PATH;
        private UICustom.ButtonCustom btnRun;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

