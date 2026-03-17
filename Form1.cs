
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Photoshop
{
    public partial class Form1 : Form
    {
        private Bitmap originalImage;
        private Bitmap processedImage;
        private Bitmap adjustedImage;


        public Form1()
        {
            InitializeComponent();
        }

        // Load Image
        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(openFileDialog.FileName);
                pictureBox1.Image = originalImage;
                processedImage = new Bitmap(originalImage);

                UpdateHistogram();
            }
        }


        private int Clamp(int value, int min, int max)
        {
            return Math.Min(Math.Max(value, min), max);
        }

        // Move Image to PictureBox2 (Arrow Button)
        private void btnArrow_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox2.Image = pictureBox1.Image;
            }
            else
            {
                MessageBox.Show("Please load an image first.");
            }
        }

        // Convert to Grayscale
        private void btnGrayscale_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            // Make the grayscale slider visible
            sliderGrayscale.Visible = true;
            labelGrayscale.Visible = true;

            // Apply grayscale effect
            processedImage = ConvertToGrayscale(originalImage, sliderGrayscale.Value / 100.0);
            pictureBox2.Image = processedImage;
        }

        // Convert to Grayscale with Intensity Adjustment
        private Bitmap ConvertToGrayscale(Bitmap original, double intensity)
        {
            Bitmap grayscaleImage = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int grayValue = (int)(pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114); // Grayscale formula
                    grayValue = (int)(grayValue * intensity);
                    grayValue = Clamp(grayValue, 0, 255);
                    Color grayColor = Color.FromArgb(pixel.A, grayValue, grayValue, grayValue);
                    grayscaleImage.SetPixel(x, y, grayColor);
                }
            }
            return grayscaleImage;
        }



        // Adjust Grayscale with Slider
        private void sliderGrayscale_Scroll(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ConvertToGrayscale(originalImage, sliderGrayscale.Value / 100.0);
                pictureBox2.Image = processedImage;
            }
        }

        // Save Image
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (processedImage == null)
            {
                MessageBox.Show("No processed image to save.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                processedImage.Save(saveFileDialog.FileName);
                MessageBox.Show("Image saved successfully.");
            }
        }



        private void trackBarRed_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            int redAdjustment = trackBarRed.Value;
            processedImage = AdjustRedTone(originalImage, redAdjustment);
            pictureBox2.Image = processedImage;
        }

        private Bitmap AdjustRedTone(Bitmap original, int redLevel)
        {
            Bitmap adjustedImage = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y); // Grayscale pixel where R = G = B
                    int baseGray = pixel.R; // Since it's grayscale, R = G = B
                    int newRed = Clamp(baseGray + redLevel, 0, 255);
                    Color newPixel = Color.FromArgb(pixel.A, newRed, baseGray, baseGray);
                    adjustedImage.SetPixel(x, y, newPixel);
                }
            }
            return adjustedImage;
        }




        private void trackBarGreen_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            int greenAdjustment = trackBarGreen.Value;
            processedImage = AdjustGreenTone(originalImage, greenAdjustment);
            pictureBox2.Image = processedImage;
        }

        private Bitmap AdjustGreenTone(Bitmap original, int greenLevel)
        {
            Bitmap adjustedImage = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int baseGray = pixel.G;
                    int newGreen = Clamp(baseGray + greenLevel, 0, 255);
                    Color newPixel = Color.FromArgb(pixel.A, baseGray, newGreen, baseGray);
                    adjustedImage.SetPixel(x, y, newPixel);
                }
            }
            return adjustedImage;
        }


        private void trackBarBlue_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            int blueAdjustment = trackBarBlue.Value;
            processedImage = AdjustBlueTone(originalImage, blueAdjustment);
            pictureBox2.Image = processedImage;
        }
        private Bitmap AdjustBlueTone(Bitmap original, int blueLevel)
        {
            Bitmap adjustedImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int newBlue = Clamp(pixel.B + blueLevel, 0, 255); // Adjust only blue, keep R and G intact
                    Color newPixel = Color.FromArgb(pixel.A, pixel.R, pixel.G, newBlue);
                    adjustedImage.SetPixel(x, y, newPixel);
                }
            }

            return adjustedImage;
        }

        private void trackBarRGB_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            int redAdjustment = trackBarRed.Value;
            int greenAdjustment = trackBarGreen.Value;
            int blueAdjustment = trackBarBlue.Value;

            processedImage = AdjustRGB(processedImage, redAdjustment, greenAdjustment, blueAdjustment);
            pictureBox2.Image = processedImage;
        }

        private Bitmap AdjustRGB(Bitmap original, int redLevel, int greenLevel, int blueLevel)
        {
            Bitmap adjustedImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);

                    int newRed = Clamp(pixel.R + redLevel, 0, 255);
                    int newGreen = Clamp(pixel.G + greenLevel, 0, 255);
                    int newBlue = Clamp(pixel.B + blueLevel, 0, 255);

                    Color newPixel = Color.FromArgb(pixel.A, newRed, newGreen, newBlue);
                    adjustedImage.SetPixel(x, y, newPixel);
                }
            }

            return adjustedImage;
        }
        private Bitmap ApplySepia(Bitmap original)
        {
            Bitmap sepiaImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int r = (int)(pixel.R * 0.393 + pixel.G * 0.769 + pixel.B * 0.189);
                    int g = (int)(pixel.R * 0.349 + pixel.G * 0.686 + pixel.B * 0.168);
                    int b = (int)(pixel.R * 0.272 + pixel.G * 0.534 + pixel.B * 0.131);
                    sepiaImage.SetPixel(x, y, Color.FromArgb(
                        Math.Min(255, r), Math.Min(255, g), Math.Min(255, b)));
                }
            }

            return sepiaImage;
        }

        private Bitmap ApplyBlackWhite(Bitmap original)
        {
            Bitmap bwImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int avg = (pixel.R + pixel.G + pixel.B) / 3;
                    bwImage.SetPixel(x, y, Color.FromArgb(avg, avg, avg));
                }
            }

            return bwImage;
        }

        private Bitmap ApplyFrozen(Bitmap original)
        {
            Bitmap frozenImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int r = pixel.B;
                    int g = pixel.G;
                    int b = pixel.R;
                    frozenImage.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }

            return frozenImage;
        }

        private void sepiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ApplySepia(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private void bWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ApplyBlackWhite(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private void frozenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ApplyFrozen(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private Bitmap ApplyFog(Bitmap original)
        {
            Bitmap fogImage = new Bitmap(original.Width, original.Height);
            Random rand = new Random();

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int fogFactor = rand.Next(-30, 30);
                    int r = Math.Min(255, Math.Max(0, pixel.R + fogFactor));
                    int g = Math.Min(255, Math.Max(0, pixel.G + fogFactor));
                    int b = Math.Min(255, Math.Max(0, pixel.B + fogFactor));
                    fogImage.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }

            return fogImage;
        }
        private Bitmap ApplyFlash(Bitmap original)
        {
            Bitmap flashImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int r = Math.Min(255, pixel.R + 50);
                    int g = Math.Min(255, pixel.G + 50);
                    int b = Math.Min(255, pixel.B + 50);
                    flashImage.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }

            return flashImage;
        }
        private Bitmap ApplyKakao(Bitmap original)
        {
            Bitmap kakaoImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int r = (int)(pixel.R * 1.1);
                    int g = (int)(pixel.G * 0.9);
                    int b = (int)(pixel.B * 0.7);
                    kakaoImage.SetPixel(x, y, Color.FromArgb(
                        Math.Min(255, r), Math.Min(255, g), Math.Min(255, b)));
                }
            }

            return kakaoImage;
        }
        private Bitmap ApplyWinter(Bitmap original)
        {
            Bitmap winterImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    int r = (int)(pixel.R * 0.8);
                    int g = (int)(pixel.G * 0.9);
                    int b = (int)(pixel.B * 1.2);
                    winterImage.SetPixel(x, y, Color.FromArgb(
                        Math.Min(255, r), Math.Min(255, g), Math.Min(255, b)));
                }
            }

            return winterImage;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e) // Fog
        {
            if (originalImage != null)
            {
                processedImage = ApplyFog(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private void flashToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ApplyFlash(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private void kakaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ApplyKakao(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private void winterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = ApplyWinter(originalImage);
                pictureBox2.Image = processedImage;
            }
        }

        private void btnMirror_Click(object sender, EventArgs e)
        {
            if (processedImage != null)
            {
                processedImage.RotateFlip(RotateFlipType.RotateNoneFlipNone);
                pictureBox2.Image = processedImage;
            }
        }

        private void btnRotate_Click(object sender, EventArgs e)
        {
            if (processedImage != null)
            {
                processedImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
                pictureBox2.Image = processedImage;
            }
        }

        private void btnText_Click(object sender, EventArgs e)
        {
            if (processedImage != null)
            {
                using (Graphics g = Graphics.FromImage(processedImage))
                {
                    string text = "ample  Text";
                    Font font = new Font("Arial", 50, FontStyle.Bold);
                    SolidBrush brush = new SolidBrush(Color.Red);
                    g.DrawString(text, font, brush, new Point(20, 20));
                    {

                    }
                    pictureBox2.Image = processedImage;
                }


            }

        }



        private void btnAdjust_Click(object sender, EventArgs e)
        {
            // Show all trackbars when "Adjust" is clicked
            trackBarRed.Visible = true;
            trackBarGreen.Visible = true;
            trackBarBlue.Visible = true;
            trackBarBrightness.Visible = true;

            trackBarOpacity.Visible = true;
            trackBarContrast.Visible = true;
            trackBarSaturation.Visible = true;
            trackBarBlur.Visible = true;
            labelRed.Visible = true;
            labelGreen.Visible = true;
            labelBlue.Visible = true;
            labelBrightness.Visible = true;

            labelOpacity.Visible = true;
            labelContrast.Visible = true;
            labelSaturation.Visible = true;
            labelBlur.Visible = true;

        }



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            trackBarRed.Visible = false;
            trackBarGreen.Visible = false;
            trackBarBlue.Visible = false;
            trackBarBrightness.Visible = false;

            trackBarOpacity.Visible = false;
            trackBarContrast.Visible = false;
            trackBarSaturation.Visible = false;
            trackBarBlur.Visible = false;
            labelRed.Visible = false;
            labelGreen.Visible = false;
            labelBlue.Visible = false;
            labelBrightness.Visible = false;
            pictureBoxHistogram.Visible = false;

            labelOpacity.Visible = false;
            labelContrast.Visible = false;
            labelSaturation.Visible = false;
            labelBlur.Visible = false;
            labelHistogram.Visible = false;
            lblWhiteThreshold.Visible = false;
            lblBlackThreshold.Visible = false;
            trackBarBlack.Visible = false;
            trackBarWhite.Visible = false;
            labelGrayscale.Visible = false;


        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                processedImage = new Bitmap(originalImage); // Restore original image
                pictureBox2.Image = processedImage;
                ResetSliders(); // Reset all adjustments
            }
        }


        private void ResetSliders()
        {
            trackBarRed.Value = 0;
            trackBarGreen.Value = 0;
            trackBarBlue.Value = 0;
            sliderGrayscale.Value = 100;
            trackBarBrightness.Value = 0;
            trackBarContrast.Value = 0;
            trackBarSaturation.Value = 0;
            trackBarOpacity.Value = 100;
            trackBarBlur.Value = 0;
        }











        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void labelBrightness_Click(object sender, EventArgs e)
        {

        }

        private bool isBinaryMode = false;

        private void btnBinaryImage_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            // Toggle binary mode
            isBinaryMode = !isBinaryMode;

            // Apply binary conversion if binary mode is active
            if (isBinaryMode)
            {
                processedImage = ConvertToBinary(adjustedImage);
            }
            else
            {
                // Revert to the last processed image without binary conversion
                processedImage = adjustedImage;
            }

            // Display the final image
            pictureBox2.Image = processedImage;
        }


        private Bitmap ConvertToBinary(Bitmap original)
        {
            Bitmap binaryImage = new Bitmap(original.Width, original.Height);
            int threshold = 128; // You can adjust this value for better results

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixelColor = original.GetPixel(x, y);
                    int grayValue = (pixelColor.R + pixelColor.G + pixelColor.B) / 3; // Convert to grayscale

                    Color newColor = grayValue < threshold ? Color.Black : Color.White;
                    binaryImage.SetPixel(x, y, newColor);
                }
            }

            return binaryImage;
        }


        private void pineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            processedImage = ApplyPineFilter(originalImage);
            pictureBox2.Image = processedImage;
        }

        private Bitmap ApplyPineFilter(Bitmap original)
        {
            Bitmap filteredImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    Color newColor = Color.FromArgb(pixel.A, pixel.R / 2, pixel.G, pixel.B / 2); // Greenish Tone
                    filteredImage.SetPixel(x, y, newColor);
                }
            }
            return filteredImage;
        }


        private void fliterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void negativeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            processedImage = ApplyNegativeFilter(originalImage);
            pictureBox2.Image = processedImage;
        }

        private Bitmap ApplyNegativeFilter(Bitmap original)
        {
            Bitmap filteredImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    Color newColor = Color.FromArgb(pixel.A, 255 - pixel.R, 255 - pixel.G, 255 - pixel.B); // Invert Colors
                    filteredImage.SetPixel(x, y, newColor);
                }
            }
            return filteredImage;
        }


        private void cobaltToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            processedImage = ApplyCobaltFilter(originalImage);
            pictureBox2.Image = processedImage;
        }

        private Bitmap ApplyCobaltFilter(Bitmap original)
        {
            Bitmap filteredImage = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);
                    Color newColor = Color.FromArgb(pixel.A, pixel.R / 2, pixel.G / 2, pixel.B); // Blue Tint
                    filteredImage.SetPixel(x, y, newColor);
                }
            }
            return filteredImage;
        }


        private void noneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            pictureBox2.Image = originalImage; // Reset to original image
        }



        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnThresholding_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            // Get initial threshold values from trackbars
            int T1 = trackBarBlack.Value;
            int T2 = trackBarWhite.Value;

            lblWhiteThreshold.Visible = true;
            lblBlackThreshold.Visible = true;
            trackBarBlack.Visible = true;
            trackBarWhite.Visible = true;

            // Apply double thresholding
            processedImage = ApplyDoubleThreshold(originalImage, T1, T2);
            pictureBox2.Image = processedImage;
        }


        // Apply double thresholding to the image
        private Bitmap ApplyDoubleThreshold(Bitmap original, int T1, int T2)
        {
            Bitmap newBitmap = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixelColor = original.GetPixel(x, y);
                    int grayValue = (pixelColor.R + pixelColor.G + pixelColor.B) / 3; // Convert to grayscale

                    Color newColor = (grayValue >= T1 && grayValue <= T2) ? Color.White : Color.Black;
                    newBitmap.SetPixel(x, y, newColor);
                }
            }
            return newBitmap;
        }

        // Event handler for the white threshold trackbar
        private void trackBarWhite_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            // Update the label for white threshold
            lblWhiteThreshold.Text = $"White Threshold (T2): {trackBarWhite.Value}";

            // Apply double thresholding with updated thresholds
            int T1 = trackBarBlack.Value;
            int T2 = trackBarWhite.Value;
            processedImage = ApplyDoubleThreshold(originalImage, T1, T2);
            pictureBox2.Image = processedImage;
        }

        // Event handler for the black threshold trackbar
        private void trackBarBlack_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            // Update the label for black threshold
            lblBlackThreshold.Text = $"Black Threshold (T1): {trackBarBlack.Value}";

            // Apply double thresholding with updated thresholds
            int T1 = trackBarBlack.Value;
            int T2 = trackBarWhite.Value;
            processedImage = ApplyDoubleThreshold(originalImage, T1, T2);
            pictureBox2.Image = processedImage;
        }

        private void btnAdaptiveBinarization_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            int windowSize = 15; // Adjustable parameter (size of local region)
            double offset = 10;  // Adjustable parameter (contrast adjustment)

            processedImage = ApplyAdaptiveBinarization(originalImage, windowSize, offset);
            pictureBox2.Image = processedImage;
        }

        private Bitmap ApplyAdaptiveBinarization(Bitmap original, int windowSize, double offset)
        {
            Bitmap binarizedImage = new Bitmap(original.Width, original.Height);
            int halfWindow = windowSize / 2;

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    // Define neighborhood region
                    int startX = Math.Max(0, x - halfWindow);
                    int startY = Math.Max(0, y - halfWindow);
                    int endX = Math.Min(original.Width - 1, x + halfWindow);
                    int endY = Math.Min(original.Height - 1, y + halfWindow);

                    int sum = 0, count = 0;

                    // Compute local mean intensity
                    for (int i = startY; i <= endY; i++)
                    {
                        for (int j = startX; j <= endX; j++)
                        {
                            Color pixel = original.GetPixel(j, i);
                            int gray = (pixel.R + pixel.G + pixel.B) / 3;
                            sum += gray;
                            count++;
                        }
                    }

                    int localThreshold = (int)(sum / count - offset);
                    Color currentPixel = original.GetPixel(x, y);
                    int grayValue = (currentPixel.R + currentPixel.G + currentPixel.B) / 3;

                    // Apply binarization
                    binarizedImage.SetPixel(x, y, grayValue > localThreshold ? Color.White : Color.Black);
                }
            }

            return binarizedImage;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }


        private void trackBarContrast_Scroll(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void TrackBar_Scroll(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            // Get values from trackbars
            float opacity = trackBarOpacity.Value / 100f;
            int brightness = trackBarBrightness.Value;
            int contrast = trackBarContrast.Value;
            int saturation = trackBarSaturation.Value;
            int blur = trackBarBlur.Value;

            // Apply opacity, brightness, contrast, saturation, and blur
            adjustedImage = ApplyImageAdjustments(originalImage, opacity, brightness, contrast, saturation, blur);

            // Apply grayscale if grayscale slider is visible
            if (sliderGrayscale.Visible)
            {
                double grayscaleIntensity = sliderGrayscale.Value / 100.0;
                adjustedImage = ConvertToGrayscale(adjustedImage, grayscaleIntensity);
            }

            // Apply RGB adjustments
            int redAdjustment = trackBarRed.Value;
            int greenAdjustment = trackBarGreen.Value;
            int blueAdjustment = trackBarBlue.Value;
            adjustedImage = AdjustRGB(adjustedImage, redAdjustment, greenAdjustment, blueAdjustment);

            // Apply binary conversion if binary mode is active
            if (isBinaryMode)
            {
                adjustedImage = ConvertToBinary(adjustedImage);
            }

            // Display the final image
            pictureBox2.Image = adjustedImage;
        }

        private Bitmap ApplyImageAdjustments(Bitmap image, float opacity, int brightness, int contrast, int saturation, int blur)
        {
            Bitmap adjustedBitmap = new Bitmap(image.Width, image.Height);

            using (Graphics g = Graphics.FromImage(adjustedBitmap))
            {
                // Apply opacity
                ColorMatrix matrix = new ColorMatrix();
                matrix.Matrix33 = opacity;
                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                // Apply brightness and contrast
                float brightnessFactor = brightness / 100f;
                float contrastFactor = 1.0f + (contrast / 100f);
                matrix.Matrix40 = brightnessFactor;
                matrix.Matrix00 = matrix.Matrix11 = matrix.Matrix22 = contrastFactor;
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                // Draw the adjusted image
                g.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }

            // Apply blur (simplified for demonstration)
            if (blur > 0)
            {
                adjustedBitmap = ApplyBlur(adjustedBitmap, blur);
            }

            return adjustedBitmap;
        }

        private Bitmap ApplyBlur(Bitmap image, int blurRadius)
        {
            // Simplified blur effect using a box blur
            Bitmap blurredBitmap = new Bitmap(image.Width, image.Height);

            using (Graphics g = Graphics.FromImage(blurredBitmap))
            {
                for (int i = 0; i < blurRadius; i++)
                {
                    g.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height), new Rectangle(1, 1, image.Width - 2, image.Height - 2), GraphicsUnit.Pixel);
                }
            }

            return blurredBitmap;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private int[,] CalculateHistogram(Bitmap image)
        {
            int[,] histogram = new int[3, 256]; // 3 channels (R, G, B), 256 values (0–255)

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixel = image.GetPixel(x, y);

                    // Count red, green, and blue values
                    histogram[0, pixel.R]++; // Red
                    histogram[1, pixel.G]++; // Green
                    histogram[2, pixel.B]++; // Blue
                }
            }

            return histogram;
        }

        private void DrawHistogram(int[,] histogram)
        {
            int width = pictureBoxHistogram.Width;
            int height = pictureBoxHistogram.Height;

            // Create a bitmap to draw the histogram
            Bitmap histogramImage = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(histogramImage))
            {
                g.Clear(Color.White);

                // Find the maximum count to scale the histogram
                int maxCount = 0;
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 256; j++)
                    {
                        if (histogram[i, j] > maxCount)
                            maxCount = histogram[i, j];
                    }
                }

                // Draw the histogram for each channel
                for (int i = 0; i < 256; i++)
                {
                    int redHeight = (int)((float)histogram[0, i] / maxCount * height);
                    int greenHeight = (int)((float)histogram[1, i] / maxCount * height);
                    int blueHeight = (int)((float)histogram[2, i] / maxCount * height);

                    // Draw red channel
                    g.DrawLine(Pens.Red, i, height, i, height - redHeight);

                    // Draw green channel
                    g.DrawLine(Pens.Green, i, height, i, height - greenHeight);

                    // Draw blue channel
                    g.DrawLine(Pens.Blue, i, height, i, height - blueHeight);
                }
            }

            // Display the histogram in the PictureBox
            pictureBoxHistogram.Image = histogramImage;
        }
        private void UpdateHistogram()
        {
            if (originalImage == null) return;

            // Calculate the histogram
            int[,] histogram = CalculateHistogram(originalImage);

            // Draw the histogram
            DrawHistogram(histogram);
        }

        private void btnHistogram_Click(object sender, EventArgs e)
        {
            pictureBoxHistogram.Visible = true;
            labelHistogram.Visible = true;
        }

        private void pictureBoxHistogram_Click(object sender, EventArgs e)
        {

        }

        private void geometricShapeDetectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (processedImage == null)
            {
                MessageBox.Show("Please process an image first!");
                return;
            }


        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void lblWhiteThreshold_Click(object sender, EventArgs e)
        {

        }

        private void labelGrayscale_Click(object sender, EventArgs e)
        {

        }

        // Add this event handler for a button or menu item
       

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void geometricShapeDetectionToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (processedImage != null)
            {
                // Open ShapeDetection form and pass the processed image
                ShapeDetection shapeDetectionForm = new ShapeDetection(processedImage);
                shapeDetectionForm.Show();
            }
            else
            {
                MessageBox.Show("Please process an image first.");
            }
        }
    }


}
