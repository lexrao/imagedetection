
using System;

namespace Photoshop
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnArrow = new System.Windows.Forms.Button();
            this.btnGrayscale = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.sliderGrayscale = new System.Windows.Forms.TrackBar();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.trackBarGreen = new System.Windows.Forms.TrackBar();
            this.trackBarBlue = new System.Windows.Forms.TrackBar();
            this.labelRed = new System.Windows.Forms.Label();
            this.labelGreen = new System.Windows.Forms.Label();
            this.labelBlue = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fliterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sepiaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.frozenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flashToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bWToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kakaoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.winterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.negativeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cobaltToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.noneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRotate = new System.Windows.Forms.Button();
            this.btnMirror = new System.Windows.Forms.Button();
            this.btnAdjust = new System.Windows.Forms.Button();
            this.trackBarRed = new System.Windows.Forms.TrackBar();
            this.btnReset = new System.Windows.Forms.Button();
            this.trackBarBrightness = new System.Windows.Forms.TrackBar();
            this.labelBrightness = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnBinaryImage = new System.Windows.Forms.Button();
            this.trackBarOpacity = new System.Windows.Forms.TrackBar();
            this.trackBarContrast = new System.Windows.Forms.TrackBar();
            this.trackBarSaturation = new System.Windows.Forms.TrackBar();
            this.trackBarBlur = new System.Windows.Forms.TrackBar();
            this.labelOpacity = new System.Windows.Forms.Label();
            this.labelContrast = new System.Windows.Forms.Label();
            this.labelSaturation = new System.Windows.Forms.Label();
            this.labelBlur = new System.Windows.Forms.Label();
            this.btnThresholding = new System.Windows.Forms.Button();
            this.btnAdaptiveBinarization = new System.Windows.Forms.Button();
            this.pictureBoxHistogram = new System.Windows.Forms.PictureBox();
            this.btnHistogram = new System.Windows.Forms.Button();
            this.labelHistogram = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.labelGrayscale = new System.Windows.Forms.Label();
            this.trackBarWhite = new System.Windows.Forms.TrackBar();
            this.lblWhiteThreshold = new System.Windows.Forms.Label();
            this.trackBarBlack = new System.Windows.Forms.TrackBar();
            this.lblBlackThreshold = new System.Windows.Forms.Label();
            this.detectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.geometricShapeDetectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.sliderGrayscale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarGreen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBlue)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBrightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarOpacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSaturation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBlur)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHistogram)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarWhite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBlack)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(25, 93);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 40);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Load Image";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnArrow
            // 
            this.btnArrow.Location = new System.Drawing.Point(486, 139);
            this.btnArrow.Name = "btnArrow";
            this.btnArrow.Size = new System.Drawing.Size(50, 50);
            this.btnArrow.TabIndex = 1;
            this.btnArrow.Text = "→";
            this.btnArrow.Click += new System.EventHandler(this.btnArrow_Click);
            // 
            // btnGrayscale
            // 
            this.btnGrayscale.Location = new System.Drawing.Point(926, 340);
            this.btnGrayscale.Name = "btnGrayscale";
            this.btnGrayscale.Size = new System.Drawing.Size(103, 40);
            this.btnGrayscale.TabIndex = 2;
            this.btnGrayscale.Text = "Grayscale";
            this.btnGrayscale.Click += new System.EventHandler(this.btnGrayscale_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(25, 139);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // sliderGrayscale
            // 
            this.sliderGrayscale.Location = new System.Drawing.Point(536, 635);
            this.sliderGrayscale.Maximum = 100;
            this.sliderGrayscale.Name = "sliderGrayscale";
            this.sliderGrayscale.Size = new System.Drawing.Size(159, 56);
            this.sliderGrayscale.TabIndex = 4;
            this.sliderGrayscale.Value = 100;
            this.sliderGrayscale.Visible = false;
            this.sliderGrayscale.Scroll += new System.EventHandler(this.sliderGrayscale_Scroll);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(131, 74);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(330, 287);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox2.Location = new System.Drawing.Point(567, 74);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(331, 287);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click_1);
            // 
            // trackBarGreen
            // 
            this.trackBarGreen.Location = new System.Drawing.Point(38, 570);
            this.trackBarGreen.Maximum = 255;
            this.trackBarGreen.Minimum = -255;
            this.trackBarGreen.Name = "trackBarGreen";
            this.trackBarGreen.Size = new System.Drawing.Size(158, 56);
            this.trackBarGreen.TabIndex = 8;
            this.trackBarGreen.TickFrequency = 10;
            this.trackBarGreen.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarGreen.Scroll += new System.EventHandler(this.trackBarGreen_Scroll);
            // 
            // trackBarBlue
            // 
            this.trackBarBlue.Location = new System.Drawing.Point(38, 632);
            this.trackBarBlue.Maximum = 255;
            this.trackBarBlue.Minimum = -255;
            this.trackBarBlue.Name = "trackBarBlue";
            this.trackBarBlue.Size = new System.Drawing.Size(158, 56);
            this.trackBarBlue.TabIndex = 9;
            this.trackBarBlue.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarBlue.Scroll += new System.EventHandler(this.trackBarBlue_Scroll);
            // 
            // labelRed
            // 
            this.labelRed.AutoSize = true;
            this.labelRed.BackColor = System.Drawing.Color.Red;
            this.labelRed.Location = new System.Drawing.Point(17, 511);
            this.labelRed.Name = "labelRed";
            this.labelRed.Size = new System.Drawing.Size(17, 16);
            this.labelRed.TabIndex = 10;
            this.labelRed.Text = "R";
            this.labelRed.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelGreen
            // 
            this.labelGreen.AutoSize = true;
            this.labelGreen.BackColor = System.Drawing.Color.Green;
            this.labelGreen.Location = new System.Drawing.Point(17, 570);
            this.labelGreen.Name = "labelGreen";
            this.labelGreen.Size = new System.Drawing.Size(17, 16);
            this.labelGreen.TabIndex = 11;
            this.labelGreen.Text = "G";
            this.labelGreen.Click += new System.EventHandler(this.label2_Click);
            // 
            // labelBlue
            // 
            this.labelBlue.AutoSize = true;
            this.labelBlue.BackColor = System.Drawing.Color.Blue;
            this.labelBlue.Location = new System.Drawing.Point(17, 635);
            this.labelBlue.Name = "labelBlue";
            this.labelBlue.Size = new System.Drawing.Size(16, 16);
            this.labelBlue.TabIndex = 12;
            this.labelBlue.Text = "B";
            this.labelBlue.Click += new System.EventHandler(this.label3_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fliterToolStripMenuItem,
            this.detectionToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1052, 28);
            this.menuStrip1.TabIndex = 13;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // fliterToolStripMenuItem
            // 
            this.fliterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.sepiaToolStripMenuItem,
            this.frozenToolStripMenuItem,
            this.flashToolStripMenuItem,
            this.bWToolStripMenuItem,
            this.kakaoToolStripMenuItem,
            this.winterToolStripMenuItem,
            this.pineToolStripMenuItem,
            this.negativeToolStripMenuItem,
            this.cobaltToolStripMenuItem,
            this.noneToolStripMenuItem});
            this.fliterToolStripMenuItem.Name = "fliterToolStripMenuItem";
            this.fliterToolStripMenuItem.Size = new System.Drawing.Size(56, 24);
            this.fliterToolStripMenuItem.Text = "Fliter";
            this.fliterToolStripMenuItem.Click += new System.EventHandler(this.fliterToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(224, 26);
            this.toolStripMenuItem1.Text = "Fog";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // sepiaToolStripMenuItem
            // 
            this.sepiaToolStripMenuItem.Name = "sepiaToolStripMenuItem";
            this.sepiaToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.sepiaToolStripMenuItem.Text = "Sepia";
            this.sepiaToolStripMenuItem.Click += new System.EventHandler(this.sepiaToolStripMenuItem_Click);
            // 
            // frozenToolStripMenuItem
            // 
            this.frozenToolStripMenuItem.Name = "frozenToolStripMenuItem";
            this.frozenToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.frozenToolStripMenuItem.Text = "Frozen";
            this.frozenToolStripMenuItem.Click += new System.EventHandler(this.frozenToolStripMenuItem_Click);
            // 
            // flashToolStripMenuItem
            // 
            this.flashToolStripMenuItem.Name = "flashToolStripMenuItem";
            this.flashToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.flashToolStripMenuItem.Text = "Flash";
            this.flashToolStripMenuItem.Click += new System.EventHandler(this.flashToolStripMenuItem_Click);
            // 
            // bWToolStripMenuItem
            // 
            this.bWToolStripMenuItem.Name = "bWToolStripMenuItem";
            this.bWToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.bWToolStripMenuItem.Text = "B/W";
            this.bWToolStripMenuItem.Click += new System.EventHandler(this.bWToolStripMenuItem_Click);
            // 
            // kakaoToolStripMenuItem
            // 
            this.kakaoToolStripMenuItem.Name = "kakaoToolStripMenuItem";
            this.kakaoToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.kakaoToolStripMenuItem.Text = "Kakao";
            this.kakaoToolStripMenuItem.Click += new System.EventHandler(this.kakaoToolStripMenuItem_Click);
            // 
            // winterToolStripMenuItem
            // 
            this.winterToolStripMenuItem.Name = "winterToolStripMenuItem";
            this.winterToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.winterToolStripMenuItem.Text = "Winter";
            this.winterToolStripMenuItem.Click += new System.EventHandler(this.winterToolStripMenuItem_Click);
            // 
            // pineToolStripMenuItem
            // 
            this.pineToolStripMenuItem.Name = "pineToolStripMenuItem";
            this.pineToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.pineToolStripMenuItem.Text = "Pine";
            this.pineToolStripMenuItem.Click += new System.EventHandler(this.pineToolStripMenuItem_Click);
            // 
            // negativeToolStripMenuItem
            // 
            this.negativeToolStripMenuItem.Name = "negativeToolStripMenuItem";
            this.negativeToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.negativeToolStripMenuItem.Text = "Negative";
            this.negativeToolStripMenuItem.Click += new System.EventHandler(this.negativeToolStripMenuItem_Click);
            // 
            // cobaltToolStripMenuItem
            // 
            this.cobaltToolStripMenuItem.Name = "cobaltToolStripMenuItem";
            this.cobaltToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cobaltToolStripMenuItem.Text = "Cobalt";
            this.cobaltToolStripMenuItem.Click += new System.EventHandler(this.cobaltToolStripMenuItem_Click);
            // 
            // noneToolStripMenuItem
            // 
            this.noneToolStripMenuItem.Name = "noneToolStripMenuItem";
            this.noneToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.noneToolStripMenuItem.Text = "None";
            this.noneToolStripMenuItem.Click += new System.EventHandler(this.noneToolStripMenuItem_Click);
            // 
            // btnRotate
            // 
            this.btnRotate.Location = new System.Drawing.Point(995, 93);
            this.btnRotate.Name = "btnRotate";
            this.btnRotate.Size = new System.Drawing.Size(62, 40);
            this.btnRotate.TabIndex = 15;
            this.btnRotate.Text = "Rotate";
            this.btnRotate.Click += new System.EventHandler(this.btnRotate_Click);
            // 
            // btnMirror
            // 
            this.btnMirror.Location = new System.Drawing.Point(926, 93);
            this.btnMirror.Name = "btnMirror";
            this.btnMirror.Size = new System.Drawing.Size(62, 40);
            this.btnMirror.TabIndex = 16;
            this.btnMirror.Text = "Mirror";
            this.btnMirror.Click += new System.EventHandler(this.btnMirror_Click);
            // 
            // btnAdjust
            // 
            this.btnAdjust.Location = new System.Drawing.Point(467, 308);
            this.btnAdjust.Name = "btnAdjust";
            this.btnAdjust.Size = new System.Drawing.Size(94, 53);
            this.btnAdjust.TabIndex = 18;
            this.btnAdjust.Text = "Adjust";
            this.btnAdjust.Click += new System.EventHandler(this.btnAdjust_Click);
            // 
            // trackBarRed
            // 
            this.trackBarRed.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarRed.Location = new System.Drawing.Point(38, 510);
            this.trackBarRed.Margin = new System.Windows.Forms.Padding(1);
            this.trackBarRed.Maximum = 255;
            this.trackBarRed.Minimum = -255;
            this.trackBarRed.Name = "trackBarRed";
            this.trackBarRed.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.trackBarRed.RightToLeftLayout = true;
            this.trackBarRed.Size = new System.Drawing.Size(160, 56);
            this.trackBarRed.TabIndex = 19;
            this.trackBarRed.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBarRed.Scroll += new System.EventHandler(this.trackBarRed_Scroll);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(25, 185);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 40);
            this.btnReset.TabIndex = 20;
            this.btnReset.Text = "Reset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // trackBarBrightness
            // 
            this.trackBarBrightness.Location = new System.Drawing.Point(825, 405);
            this.trackBarBrightness.Maximum = 100;
            this.trackBarBrightness.Minimum = -100;
            this.trackBarBrightness.Name = "trackBarBrightness";
            this.trackBarBrightness.Size = new System.Drawing.Size(204, 56);
            this.trackBarBrightness.TabIndex = 4;
            this.trackBarBrightness.Scroll += new System.EventHandler(this.TrackBar_Scroll);
            // 
            // labelBrightness
            // 
            this.labelBrightness.AutoSize = true;
            this.labelBrightness.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelBrightness.Location = new System.Drawing.Point(743, 420);
            this.labelBrightness.Name = "labelBrightness";
            this.labelBrightness.Size = new System.Drawing.Size(70, 16);
            this.labelBrightness.TabIndex = 25;
            this.labelBrightness.Text = "Brightness";
            this.labelBrightness.Click += new System.EventHandler(this.labelBrightness_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(25, 231);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 40);
            this.button1.TabIndex = 31;
            this.button1.Text = "Undo";
            // 
            // btnBinaryImage
            // 
            this.btnBinaryImage.Location = new System.Drawing.Point(926, 294);
            this.btnBinaryImage.Name = "btnBinaryImage";
            this.btnBinaryImage.Size = new System.Drawing.Size(103, 40);
            this.btnBinaryImage.TabIndex = 32;
            this.btnBinaryImage.Text = "Binaryimage";
            this.btnBinaryImage.Click += new System.EventHandler(this.btnBinaryImage_Click);
            // 
            // trackBarOpacity
            // 
            this.trackBarOpacity.Location = new System.Drawing.Point(825, 457);
            this.trackBarOpacity.Maximum = 100;
            this.trackBarOpacity.Name = "trackBarOpacity";
            this.trackBarOpacity.Size = new System.Drawing.Size(204, 56);
            this.trackBarOpacity.TabIndex = 3;
            this.trackBarOpacity.Scroll += new System.EventHandler(this.TrackBar_Scroll);
            // 
            // trackBarContrast
            // 
            this.trackBarContrast.Location = new System.Drawing.Point(825, 644);
            this.trackBarContrast.Maximum = 100;
            this.trackBarContrast.Minimum = -100;
            this.trackBarContrast.Name = "trackBarContrast";
            this.trackBarContrast.Size = new System.Drawing.Size(204, 56);
            this.trackBarContrast.TabIndex = 5;
            this.trackBarContrast.Scroll += new System.EventHandler(this.TrackBar_Scroll);
            // 
            // trackBarSaturation
            // 
            this.trackBarSaturation.Location = new System.Drawing.Point(825, 530);
            this.trackBarSaturation.Maximum = 100;
            this.trackBarSaturation.Minimum = -100;
            this.trackBarSaturation.Name = "trackBarSaturation";
            this.trackBarSaturation.Size = new System.Drawing.Size(204, 56);
            this.trackBarSaturation.TabIndex = 6;
            this.trackBarSaturation.Scroll += new System.EventHandler(this.TrackBar_Scroll);
            // 
            // trackBarBlur
            // 
            this.trackBarBlur.Location = new System.Drawing.Point(825, 597);
            this.trackBarBlur.Name = "trackBarBlur";
            this.trackBarBlur.Size = new System.Drawing.Size(204, 56);
            this.trackBarBlur.TabIndex = 7;
            this.trackBarBlur.Scroll += new System.EventHandler(this.TrackBar_Scroll);
            // 
            // labelOpacity
            // 
            this.labelOpacity.AutoSize = true;
            this.labelOpacity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelOpacity.Location = new System.Drawing.Point(743, 479);
            this.labelOpacity.Name = "labelOpacity";
            this.labelOpacity.Size = new System.Drawing.Size(53, 16);
            this.labelOpacity.TabIndex = 37;
            this.labelOpacity.Text = "Opacity";
            this.labelOpacity.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // labelContrast
            // 
            this.labelContrast.AutoSize = true;
            this.labelContrast.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelContrast.Location = new System.Drawing.Point(743, 659);
            this.labelContrast.Name = "labelContrast";
            this.labelContrast.Size = new System.Drawing.Size(56, 16);
            this.labelContrast.TabIndex = 38;
            this.labelContrast.Text = "Contrast";
            // 
            // labelSaturation
            // 
            this.labelSaturation.AutoSize = true;
            this.labelSaturation.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelSaturation.Location = new System.Drawing.Point(743, 535);
            this.labelSaturation.Name = "labelSaturation";
            this.labelSaturation.Size = new System.Drawing.Size(67, 16);
            this.labelSaturation.TabIndex = 39;
            this.labelSaturation.Text = "Saturation";
            // 
            // labelBlur
            // 
            this.labelBlur.AutoSize = true;
            this.labelBlur.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelBlur.Location = new System.Drawing.Point(743, 597);
            this.labelBlur.Name = "labelBlur";
            this.labelBlur.Size = new System.Drawing.Size(30, 16);
            this.labelBlur.TabIndex = 40;
            this.labelBlur.Text = "Blur";
            // 
            // btnThresholding
            // 
            this.btnThresholding.Location = new System.Drawing.Point(926, 248);
            this.btnThresholding.Name = "btnThresholding";
            this.btnThresholding.Size = new System.Drawing.Size(103, 40);
            this.btnThresholding.TabIndex = 41;
            this.btnThresholding.Text = "Thresholding ";
            this.btnThresholding.Click += new System.EventHandler(this.btnThresholding_Click);
            // 
            // btnAdaptiveBinarization
            // 
            this.btnAdaptiveBinarization.Location = new System.Drawing.Point(926, 202);
            this.btnAdaptiveBinarization.Name = "btnAdaptiveBinarization";
            this.btnAdaptiveBinarization.Size = new System.Drawing.Size(103, 40);
            this.btnAdaptiveBinarization.TabIndex = 42;
            this.btnAdaptiveBinarization.Text = "Adaptive Binarization";
            this.btnAdaptiveBinarization.Click += new System.EventHandler(this.btnAdaptiveBinarization_Click);
            // 
            // pictureBoxHistogram
            // 
            this.pictureBoxHistogram.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxHistogram.Location = new System.Drawing.Point(202, 436);
            this.pictureBoxHistogram.Name = "pictureBoxHistogram";
            this.pictureBoxHistogram.Size = new System.Drawing.Size(297, 252);
            this.pictureBoxHistogram.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxHistogram.TabIndex = 43;
            this.pictureBoxHistogram.TabStop = false;
            this.pictureBoxHistogram.Click += new System.EventHandler(this.pictureBoxHistogram_Click);
            // 
            // btnHistogram
            // 
            this.btnHistogram.Location = new System.Drawing.Point(25, 277);
            this.btnHistogram.Name = "btnHistogram";
            this.btnHistogram.Size = new System.Drawing.Size(100, 40);
            this.btnHistogram.TabIndex = 44;
            this.btnHistogram.Text = "Histogram";
            this.btnHistogram.Click += new System.EventHandler(this.btnHistogram_Click);
            // 
            // labelHistogram
            // 
            this.labelHistogram.AutoSize = true;
            this.labelHistogram.ForeColor = System.Drawing.SystemColors.ControlText;
            this.labelHistogram.Location = new System.Drawing.Point(199, 407);
            this.labelHistogram.Name = "labelHistogram";
            this.labelHistogram.Size = new System.Drawing.Size(69, 16);
            this.labelHistogram.TabIndex = 45;
            this.labelHistogram.Text = "Histogram";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(459, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 16);
            this.label1.TabIndex = 46;
            this.label1.Text = "PHOTOSHOP";
            this.label1.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // labelGrayscale
            // 
            this.labelGrayscale.AutoSize = true;
            this.labelGrayscale.Location = new System.Drawing.Point(550, 616);
            this.labelGrayscale.Name = "labelGrayscale";
            this.labelGrayscale.Size = new System.Drawing.Size(69, 16);
            this.labelGrayscale.TabIndex = 47;
            this.labelGrayscale.Text = "Grayscale";
            this.labelGrayscale.Click += new System.EventHandler(this.labelGrayscale_Click);
            // 
            // trackBarWhite
            // 
            this.trackBarWhite.Location = new System.Drawing.Point(536, 439);
            this.trackBarWhite.Maximum = 255;
            this.trackBarWhite.Name = "trackBarWhite";
            this.trackBarWhite.Size = new System.Drawing.Size(159, 56);
            this.trackBarWhite.TabIndex = 0;
            this.trackBarWhite.Value = 180;
            this.trackBarWhite.Scroll += new System.EventHandler(this.trackBarWhite_Scroll);
            // 
            // lblWhiteThreshold
            // 
            this.lblWhiteThreshold.Location = new System.Drawing.Point(550, 413);
            this.lblWhiteThreshold.Name = "lblWhiteThreshold";
            this.lblWhiteThreshold.Size = new System.Drawing.Size(100, 23);
            this.lblWhiteThreshold.TabIndex = 1;
            this.lblWhiteThreshold.Text = "White";
            this.lblWhiteThreshold.Click += new System.EventHandler(this.lblWhiteThreshold_Click);
            // 
            // trackBarBlack
            // 
            this.trackBarBlack.Location = new System.Drawing.Point(536, 535);
            this.trackBarBlack.Maximum = 255;
            this.trackBarBlack.Name = "trackBarBlack";
            this.trackBarBlack.Size = new System.Drawing.Size(159, 56);
            this.trackBarBlack.TabIndex = 2;
            this.trackBarBlack.Value = 100;
            this.trackBarBlack.Scroll += new System.EventHandler(this.trackBarBlack_Scroll);
            // 
            // lblBlackThreshold
            // 
            this.lblBlackThreshold.Location = new System.Drawing.Point(550, 511);
            this.lblBlackThreshold.Name = "lblBlackThreshold";
            this.lblBlackThreshold.Size = new System.Drawing.Size(100, 23);
            this.lblBlackThreshold.TabIndex = 3;
            this.lblBlackThreshold.Text = "Black";
            // 
            // detectionToolStripMenuItem
            // 
            this.detectionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.geometricShapeDetectionToolStripMenuItem});
            this.detectionToolStripMenuItem.Name = "detectionToolStripMenuItem";
            this.detectionToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.detectionToolStripMenuItem.Text = "Detection";
            // 
            // geometricShapeDetectionToolStripMenuItem
            // 
            this.geometricShapeDetectionToolStripMenuItem.Name = "geometricShapeDetectionToolStripMenuItem";
            this.geometricShapeDetectionToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.geometricShapeDetectionToolStripMenuItem.Text = "Detection";
            this.geometricShapeDetectionToolStripMenuItem.Click += new System.EventHandler(this.geometricShapeDetectionToolStripMenuItem_Click_1);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1052, 712);
            this.Controls.Add(this.trackBarWhite);
            this.Controls.Add(this.lblWhiteThreshold);
            this.Controls.Add(this.trackBarBlack);
            this.Controls.Add(this.lblBlackThreshold);
            this.Controls.Add(this.labelGrayscale);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelHistogram);
            this.Controls.Add(this.btnHistogram);
            this.Controls.Add(this.pictureBoxHistogram);
            this.Controls.Add(this.btnAdaptiveBinarization);
            this.Controls.Add(this.btnThresholding);
            this.Controls.Add(this.labelBlur);
            this.Controls.Add(this.labelSaturation);
            this.Controls.Add(this.labelContrast);
            this.Controls.Add(this.labelOpacity);
            this.Controls.Add(this.trackBarBlur);
            this.Controls.Add(this.trackBarSaturation);
            this.Controls.Add(this.trackBarContrast);
            this.Controls.Add(this.trackBarOpacity);
            this.Controls.Add(this.btnBinaryImage);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelBrightness);
            this.Controls.Add(this.trackBarBrightness);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.trackBarRed);
            this.Controls.Add(this.btnAdjust);
            this.Controls.Add(this.btnMirror);
            this.Controls.Add(this.btnRotate);
            this.Controls.Add(this.labelBlue);
            this.Controls.Add(this.labelGreen);
            this.Controls.Add(this.labelRed);
            this.Controls.Add(this.trackBarBlue);
            this.Controls.Add(this.trackBarGreen);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnArrow);
            this.Controls.Add(this.btnGrayscale);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.sliderGrayscale);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Photoshop";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sliderGrayscale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarGreen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBlue)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBrightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarOpacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSaturation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBlur)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxHistogram)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarWhite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBlack)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnArrow;
        private System.Windows.Forms.Button btnGrayscale;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TrackBar sliderGrayscale;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TrackBar trackBarGreen;
        private System.Windows.Forms.TrackBar trackBarBlue;
        private System.Windows.Forms.Label labelRed;
        private System.Windows.Forms.Label labelGreen;
        private System.Windows.Forms.Label labelBlue;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fliterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sepiaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem frozenToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem flashToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bWToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kakaoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem winterToolStripMenuItem;
        private System.Windows.Forms.Button btnRotate;
        private System.Windows.Forms.Button btnMirror;
        private System.Windows.Forms.Button btnAdjust;
        private System.Windows.Forms.TrackBar trackBarRed;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.TrackBar trackBarBrightness;
        private System.Windows.Forms.Label labelBrightness;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnBinaryImage;
        private System.Windows.Forms.ToolStripMenuItem pineToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem negativeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cobaltToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem noneToolStripMenuItem;
        private System.Windows.Forms.TrackBar trackBarOpacity;
        private System.Windows.Forms.TrackBar trackBarContrast;
        private System.Windows.Forms.TrackBar trackBarSaturation;
        private System.Windows.Forms.TrackBar trackBarBlur;
        private System.Windows.Forms.Label labelOpacity;
        private System.Windows.Forms.Label labelContrast;
        private System.Windows.Forms.Label labelSaturation;
        private System.Windows.Forms.Label labelBlur;
        private System.Windows.Forms.Button btnThresholding;
        private System.Windows.Forms.Button btnAdaptiveBinarization;
        private System.Windows.Forms.PictureBox pictureBoxHistogram;
        private System.Windows.Forms.Button btnHistogram;
        private System.Windows.Forms.Label labelHistogram;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelGrayscale;
        private System.Windows.Forms.TrackBar trackBarWhite;
        private System.Windows.Forms.TrackBar trackBarBlack;
        private System.Windows.Forms.Label lblWhiteThreshold;
        private System.Windows.Forms.Label lblBlackThreshold;
        private System.Windows.Forms.ToolStripMenuItem detectionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem geometricShapeDetectionToolStripMenuItem;
    }
}
