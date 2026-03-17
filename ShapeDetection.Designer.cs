namespace Photoshop
{
    partial class ShapeDetection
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
            this.pictureBoxProcessed = new System.Windows.Forms.PictureBox();
            this.btnDetect = new System.Windows.Forms.Button();
            this.listResults = new System.Windows.Forms.ListView();
            this.labelCircle = new System.Windows.Forms.Label();
            this.labelRectangle = new System.Windows.Forms.Label();
            this.labelTriangle = new System.Windows.Forms.Label();
            this.labelSquare = new System.Windows.Forms.Label();
            this.labelOther = new System.Windows.Forms.Label();
            this.btnDetectColors = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProcessed)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxProcessed
            // 
            this.pictureBoxProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxProcessed.Location = new System.Drawing.Point(61, 57);
            this.pictureBoxProcessed.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxProcessed.Name = "pictureBoxProcessed";
            this.pictureBoxProcessed.Size = new System.Drawing.Size(533, 492);
            this.pictureBoxProcessed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProcessed.TabIndex = 1;
            this.pictureBoxProcessed.TabStop = false;
            // 
            // btnDetect
            // 
            this.btnDetect.Location = new System.Drawing.Point(628, 70);
            this.btnDetect.Margin = new System.Windows.Forms.Padding(4);
            this.btnDetect.Name = "btnDetect";
            this.btnDetect.Size = new System.Drawing.Size(133, 37);
            this.btnDetect.TabIndex = 3;
            this.btnDetect.Text = "Detect Shapes";
            this.btnDetect.UseVisualStyleBackColor = true;
            this.btnDetect.Click += new System.EventHandler(this.btnDetect_Click);
            // 
            // listResults
            // 
            this.listResults.HideSelection = false;
            this.listResults.Location = new System.Drawing.Point(606, 401);
            this.listResults.Margin = new System.Windows.Forms.Padding(4);
            this.listResults.Name = "listResults";
            this.listResults.Size = new System.Drawing.Size(547, 184);
            this.listResults.TabIndex = 4;
            this.listResults.UseCompatibleStateImageBehavior = false;
            this.listResults.View = System.Windows.Forms.View.Details;
            this.listResults.SelectedIndexChanged += new System.EventHandler(this.listResults_SelectedIndexChanged);
            // 
            // labelCircle
            // 
            this.labelCircle.AutoSize = true;
            this.labelCircle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCircle.Location = new System.Drawing.Point(601, 122);
            this.labelCircle.Name = "labelCircle";
            this.labelCircle.Size = new System.Drawing.Size(239, 29);
            this.labelCircle.TabIndex = 5;
            this.labelCircle.Text = "Number of Circle: 0";
            this.labelCircle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelRectangle
            // 
            this.labelRectangle.AutoSize = true;
            this.labelRectangle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelRectangle.Location = new System.Drawing.Point(601, 180);
            this.labelRectangle.Name = "labelRectangle";
            this.labelRectangle.Size = new System.Drawing.Size(288, 29);
            this.labelRectangle.TabIndex = 6;
            this.labelRectangle.Text = "Number of Rectangle: 0";
            this.labelRectangle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelTriangle
            // 
            this.labelTriangle.AutoSize = true;
            this.labelTriangle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTriangle.Location = new System.Drawing.Point(601, 242);
            this.labelTriangle.Name = "labelTriangle";
            this.labelTriangle.Size = new System.Drawing.Size(268, 29);
            this.labelTriangle.TabIndex = 7;
            this.labelTriangle.Text = "Number of Triangle: 0";
            this.labelTriangle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelSquare
            // 
            this.labelSquare.AutoSize = true;
            this.labelSquare.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSquare.Location = new System.Drawing.Point(601, 298);
            this.labelSquare.Name = "labelSquare";
            this.labelSquare.Size = new System.Drawing.Size(254, 29);
            this.labelSquare.TabIndex = 8;
            this.labelSquare.Text = "Number of Square: 0";
            this.labelSquare.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelOther
            // 
            this.labelOther.AutoSize = true;
            this.labelOther.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOther.Location = new System.Drawing.Point(601, 351);
            this.labelOther.Name = "labelOther";
            this.labelOther.Size = new System.Drawing.Size(235, 29);
            this.labelOther.TabIndex = 9;
            this.labelOther.Text = "Number of Other: 0";
            this.labelOther.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDetectColors
            // 
            this.btnDetectColors.Location = new System.Drawing.Point(962, 70);
            this.btnDetectColors.Margin = new System.Windows.Forms.Padding(4);
            this.btnDetectColors.Name = "btnDetectColors";
            this.btnDetectColors.Size = new System.Drawing.Size(133, 37);
            this.btnDetectColors.TabIndex = 10;
            this.btnDetectColors.Text = "Detect Colors";
            this.btnDetectColors.UseVisualStyleBackColor = true;
            this.btnDetectColors.Click += new System.EventHandler(this.btnDetectColors_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // ShapeDetection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1173, 800);
            this.Controls.Add(this.btnDetectColors);
            this.Controls.Add(this.labelOther);
            this.Controls.Add(this.labelSquare);
            this.Controls.Add(this.labelTriangle);
            this.Controls.Add(this.labelRectangle);
            this.Controls.Add(this.labelCircle);
            this.Controls.Add(this.listResults);
            this.Controls.Add(this.btnDetect);
            this.Controls.Add(this.pictureBoxProcessed);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ShapeDetection";
            this.Text = "Shape Detection";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProcessed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBoxProcessed;
        private System.Windows.Forms.Button btnDetect;
        private System.Windows.Forms.ListView listResults;
        private System.Windows.Forms.Label labelCircle;
        private System.Windows.Forms.Label labelRectangle;
        private System.Windows.Forms.Label labelTriangle;
        private System.Windows.Forms.Label labelSquare;
        private System.Windows.Forms.Label labelOther;
        private System.Windows.Forms.Button btnDetectColors;
        private System.Windows.Forms.ImageList imageList1;
    }
}