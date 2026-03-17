using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Photoshop
{
    public partial class ShapeDetection : Form
    {
        private Bitmap originalImage;
        private Bitmap processedImage;
        private Point[] simplified; // Store simplified contour for use in scoring

        public ShapeDetection(Bitmap processedImage)
        {
            InitializeComponent();
            InitializeUI();
            this.originalImage = processedImage;
            pictureBoxProcessed.Image = processedImage;
        }

        private void InitializeUI()
        {
            // Initialize ListView for shape details
            listResults.Columns.Add("Shape Type", 150);
            listResults.Columns.Add("Center X", 100);
            listResults.Columns.Add("Center Y", 100);
            listResults.Columns.Add("Size", 100);
            listResults.Columns.Add("Confidence", 100);

            // Hook up the Detect Shapes button
            btnDetect.Click += (s, e) => DetectShapes(pictureBoxProcessed, pictureBoxProcessed);
        }

        private void DetectShapes(PictureBox originalPictureBox, PictureBox processedPictureBox)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            processedImage = new Bitmap(originalImage.Width, originalImage.Height);
            using (Graphics g = Graphics.FromImage(processedImage))
            {
                g.DrawImage(originalImage, 0, 0);
            }

            Bitmap grayscale = ConvertToGrayscale(originalImage);
            Bitmap edges = DetectEdges(grayscale);
            List<Point[]> contours = FindContours(edges);
            List<DetectedShape> detectedShapes = new List<DetectedShape>();

            using (Graphics g = Graphics.FromImage(processedImage))
            {
                foreach (Point[] contour in contours)
                {
                    if (contour.Length < 5) continue;
                    DetectedShape shape = ClassifyShape(contour);
                    if (shape != null)
                    {
                        detectedShapes.Add(shape);
                        DrawShape(g, shape, contour);
                    }
                }
            }

            processedPictureBox.Image = processedImage;

            // Update ListView with detected shapes
            listResults.Items.Clear();
            foreach (DetectedShape shape in detectedShapes)
            {
                ListViewItem item = new ListViewItem(shape.Type.ToString());
                item.SubItems.Add(shape.CenterX.ToString());
                item.SubItems.Add(shape.CenterY.ToString());
                item.SubItems.Add(shape.Size.ToString("F1"));
                item.SubItems.Add((shape.Confidence * 100).ToString("F1") + "%");
                listResults.Items.Add(item);
            }

            // Count shapes and update labels
            int circleCount = detectedShapes.Count(s => s.Type == ShapeType.Circle);
            int rectangleCount = detectedShapes.Count(s => s.Type == ShapeType.Rectangle);
            int triangleCount = detectedShapes.Count(s => s.Type == ShapeType.Triangle);
            int squareCount = detectedShapes.Count(s => s.Type == ShapeType.Square);
            int otherCount = detectedShapes.Count(s => s.Type == ShapeType.Other);

            // Debug log to verify counts
            Console.WriteLine($"Circle: {circleCount}, Rectangle: {rectangleCount}, Triangle: {triangleCount}, Square: {squareCount}, Other: {otherCount}");

            // Update label texts
            labelCircle.Text = $"Number of Circle: {circleCount}";
            labelRectangle.Text = $"Number of Rectangle: {rectangleCount}";
            labelTriangle.Text = $"Number of Triangle: {triangleCount}";
            labelSquare.Text = $"Number of Square: {squareCount}";
            labelOther.Text = $"Number of Other: {otherCount}";

            // Force UI refresh
            this.Refresh();
        }

        private Bitmap ConvertToGrayscale(Bitmap original)
        {
            Bitmap grayscale = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixelColor = original.GetPixel(x, y);
                    int grayValue = (int)(pixelColor.R * 0.299 + pixelColor.G * 0.587 + pixelColor.B * 0.114);
                    grayscale.SetPixel(x, y, Color.FromArgb(grayValue, grayValue, grayValue));
                }
            }
            return grayscale;
        }

        private Bitmap DetectEdges(Bitmap grayscale)
        {
            Bitmap edgeImage = new Bitmap(grayscale.Width, grayscale.Height);
            int[,] sobelX = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
            int[,] sobelY = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };

            Bitmap blurred = new Bitmap(grayscale.Width, grayscale.Height);
            for (int y = 2; y < grayscale.Height - 2; y++)
            {
                for (int x = 2; x < grayscale.Width - 2; x++)
                {
                    int sum = 0, count = 0;
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            if (x + kx >= 0 && x + kx < grayscale.Width && y + ky >= 0 && y + ky < grayscale.Height)
                            {
                                sum += grayscale.GetPixel(x + kx, y + ky).R;
                                count++;
                            }
                        }
                    }
                    int avg = sum / count;
                    blurred.SetPixel(x, y, Color.FromArgb(avg, avg, avg));
                }
            }

            int maxMagnitude = 0;
            int[,] magnitudes = new int[grayscale.Width, grayscale.Height];
            for (int y = 1; y < grayscale.Height - 1; y++)
            {
                for (int x = 1; x < grayscale.Width - 1; x++)
                {
                    int gx = 0, gy = 0;
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            int intensity = blurred.GetPixel(x + kx, y + ky).R;
                            gx += intensity * sobelX[ky + 1, kx + 1];
                            gy += intensity * sobelY[ky + 1, kx + 1];
                        }
                    }
                    int magnitude = (int)Math.Sqrt(gx * gx + gy * gy);
                    magnitudes[x, y] = magnitude;
                    if (magnitude > maxMagnitude) maxMagnitude = magnitude;
                }
            }

            double thresholdRatio = 0.05; // Adjusted for better edge detection
            int threshold = (int)(maxMagnitude * thresholdRatio);
            for (int y = 0; y < grayscale.Height; y++)
            {
                for (int x = 0; x < grayscale.Width; x++)
                {
                    if (y > 0 && y < grayscale.Height - 1 && x > 0 && x < grayscale.Width - 1)
                        edgeImage.SetPixel(x, y, magnitudes[x, y] > threshold ? Color.White : Color.Black);
                    else
                        edgeImage.SetPixel(x, y, Color.Black);
                }
            }
            return edgeImage;
        }

        private List<Point[]> FindContours(Bitmap edgeImage)
        {
            List<Point[]> contours = new List<Point[]>();
            bool[,] visited = new bool[edgeImage.Width, edgeImage.Height];
            for (int y = 0; y < edgeImage.Height; y++)
            {
                for (int x = 0; x < edgeImage.Width; x++)
                {
                    if (edgeImage.GetPixel(x, y).R > 200 && !visited[x, y])
                    {
                        List<Point> contour = new List<Point>();
                        TraceContour(edgeImage, visited, x, y, contour);
                        if (contour.Count > 15) contours.Add(contour.ToArray());
                    }
                }
            }
            return contours;
        }

        private void TraceContour(Bitmap edgeImage, bool[,] visited, int startX, int startY, List<Point> contour)
        {
            Stack<Point> stack = new Stack<Point>();
            stack.Push(new Point(startX, startY));
            while (stack.Count > 0)
            {
                Point current = stack.Pop();
                int x = current.X, y = current.Y;
                if (x < 0 || y < 0 || x >= edgeImage.Width || y >= edgeImage.Height || visited[x, y]) continue;
                if (edgeImage.GetPixel(x, y).R > 200)
                {
                    visited[x, y] = true;
                    contour.Add(current);
                    stack.Push(new Point(x + 1, y));
                    stack.Push(new Point(x - 1, y));
                    stack.Push(new Point(x, y + 1));
                    stack.Push(new Point(x, y - 1));
                    stack.Push(new Point(x + 1, y + 1));
                    stack.Push(new Point(x - 1, y - 1));
                    stack.Push(new Point(x + 1, y - 1));
                    stack.Push(new Point(x - 1, y + 1));
                }
            }
        }

        private DetectedShape ClassifyShape(Point[] contour)
        {
            double cx = contour.Average(p => p.X);
            double cy = contour.Average(p => p.Y);
            double[] distances = contour.Select(p => Math.Sqrt((p.X - cx) * (p.X - cx) + (p.Y - cy) * (p.Y - cy))).ToArray();
            double meanDist = distances.Average();
            double stdDev = Math.Sqrt(distances.Select(d => (d - meanDist) * (d - meanDist)).Average());
            double circularity = stdDev / meanDist;
            double area = CalculateContourArea(contour);
            double perimeter = CalculateContourPerimeter(contour);
            double compactness = (4 * Math.PI * area) / (perimeter * perimeter);
            double epsilon = Math.Max(3.0, perimeter * 0.01);
            simplified = SimplifyContour(contour, epsilon); // Store for use in scoring
            int corners = simplified.Length;
            double convexHullArea = CalculateConvexHullArea(contour);
            double convexity = area / convexHullArea;
            double[] signature = CalculateShapeSignature(contour, cx, cy, 36);
            double[] normalizedSignature = NormalizeSignature(signature);
            double signatureVariance = CalculateSignatureVariance(normalizedSignature);

            double[] sideLengths = null;
            if (corners == 4)
            {
                sideLengths = new double[4];
                for (int i = 0; i < 4; i++)
                {
                    int next = (i + 1) % 4;
                    sideLengths[i] = Math.Sqrt(Math.Pow(simplified[next].X - simplified[i].X, 2) +
                                             Math.Pow(simplified[next].Y - simplified[i].Y, 2));
                }
            }

            using (System.IO.StreamWriter file = new System.IO.StreamWriter("shape_metrics.txt", true))
            {
                file.WriteLine($"Shape at ({cx},{cy}): Circularity={circularity:F3}, Compactness={compactness:F3}, " +
                               $"Corners={corners}, Convexity={convexity:F3}, SignatureVar={signatureVariance:F3}" +
                               (sideLengths != null ? $", SideLengths={string.Join(",", sideLengths.Select(s => s.ToString("F1")))}" : ""));
            }

            DetectedShape shape = new DetectedShape
            {
                CenterX = (int)cx,
                CenterY = (int)cy,
                Size = meanDist * 2,
                Metrics = new Dictionary<string, double>
                {
                    { "Circularity", circularity },
                    { "Compactness", compactness },
                    { "Corners", corners },
                    { "Convexity", convexity },
                    { "SignatureVariance", signatureVariance }
                }
            };

            double circleScore = ScoreForCircle(circularity, compactness, corners, convexity, signatureVariance);
            double rectangleScore = ScoreForRectangle(circularity, compactness, corners, convexity, signatureVariance);
            double triangleScore = ScoreForTriangle(circularity, compactness, corners, convexity, signatureVariance);
            double squareScore = ScoreForSquare(circularity, compactness, corners, convexity, signatureVariance, sideLengths);
            double pentagonScore = ScoreForPentagon(circularity, compactness, corners, convexity, signatureVariance);
            double hexagonScore = ScoreForHexagon(circularity, compactness, corners, convexity, signatureVariance);

            Dictionary<ShapeType, double> scores = new Dictionary<ShapeType, double>
            {
                { ShapeType.Circle, circleScore },
                { ShapeType.Rectangle, rectangleScore },
                { ShapeType.Triangle, triangleScore },
                { ShapeType.Square, squareScore },
                { ShapeType.Pentagon, pentagonScore },
                { ShapeType.Hexagon, hexagonScore }
            };

            var bestMatch = scores.OrderByDescending(x => x.Value).First();
            shape.Type = bestMatch.Key;
            shape.Confidence = bestMatch.Value;

            if (shape.Confidence < 0.4)
            {
                shape.Type = ShapeType.Other;
                shape.Confidence = 0.5;
            }

            return shape;
        }

        private double CalculateContourArea(Point[] contour)
        {
            double area = 0;
            int j = contour.Length - 1;
            for (int i = 0; i < contour.Length; i++)
            {
                area += (contour[j].X + contour[i].X) * (contour[j].Y - contour[i].Y);
                j = i;
            }
            return Math.Abs(area / 2.0);
        }

        private double CalculateContourPerimeter(Point[] contour)
        {
            double perimeter = 0;
            for (int i = 0; i < contour.Length; i++)
            {
                int j = (i + 1) % contour.Length;
                perimeter += Math.Sqrt(Math.Pow(contour[i].X - contour[j].X, 2) + Math.Pow(contour[i].Y - contour[j].Y, 2));
            }
            return perimeter;
        }

        private Point[] SimplifyContour(Point[] contour, double epsilon)
        {
            if (contour.Length <= 2) return contour;
            int index = 0;
            double maxDistance = 0;
            for (int i = 1; i < contour.Length - 1; i++)
            {
                double distance = PerpendicularDistance(contour[i], contour[0], contour[contour.Length - 1]);
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    index = i;
                }
            }
            if (maxDistance > epsilon)
            {
                Point[] points1 = SimplifyContour(contour.Take(index + 1).ToArray(), epsilon);
                Point[] points2 = SimplifyContour(contour.Skip(index).ToArray(), epsilon);
                return points1.Take(points1.Length - 1).Concat(points2).ToArray();
            }
            return new[] { contour[0], contour[contour.Length - 1] };
        }

        private double PerpendicularDistance(Point point, Point lineStart, Point lineEnd)
        {
            double area = Math.Abs(0.5 * (lineStart.X * (lineEnd.Y - point.Y) + lineEnd.X * (point.Y - lineStart.Y) + point.X * (lineStart.Y - lineEnd.Y)));
            double bottom = Math.Sqrt(Math.Pow(lineEnd.X - lineStart.X, 2) + Math.Pow(lineEnd.Y - lineStart.Y, 2));
            return area / bottom * 2;
        }

        private void DrawShape(Graphics g, DetectedShape shape, Point[] contour)
        {
            Pen circlePen = new Pen(Color.Green, 2);
            Pen rectanglePen = new Pen(Color.Blue, 2);
            Pen trianglePen = new Pen(Color.Red, 2);
            Pen squarePen = new Pen(Color.Yellow, 2);
            Pen otherPen = new Pen(Color.Purple, 2);
            Font font = new Font("Arial", 10, FontStyle.Bold);
            Brush textBrush = Brushes.White;
            Brush shadowBrush = Brushes.Black;
            Brush redDotBrush = Brushes.Red; // Brush for the red dot

            Pen contourPen;
            string shapeLabel;
            switch (shape.Type)
            {
                case ShapeType.Circle:
                    contourPen = circlePen;
                    shapeLabel = "Circle";
                    break;
                case ShapeType.Rectangle:
                    contourPen = rectanglePen;
                    shapeLabel = "Rectangle";
                    break;
                case ShapeType.Triangle:
                    contourPen = trianglePen;
                    shapeLabel = "Triangle";
                    break;
                case ShapeType.Square:
                    contourPen = squarePen;
                    shapeLabel = "Square";
                    break;
                default:
                    contourPen = otherPen;
                    shapeLabel = "Other";
                    break;
            }

            // Draw the shape contour
            g.DrawPolygon(contourPen, contour);

            // Draw the shape label with a shadow
            g.DrawString(shapeLabel, font, shadowBrush, shape.CenterX - 1, shape.CenterY - 1);
            g.DrawString(shapeLabel, font, textBrush, shape.CenterX, shape.CenterY);

            // Draw a red dot below the shape label instead of the confidence percentage
            float dotSize = 5; // Size of the red dot
            float dotX = shape.CenterX - dotSize / 2; // Center the dot horizontally
            float dotY = shape.CenterY + 15; // Position the dot 15 pixels below the label
            g.FillEllipse(redDotBrush, dotX, dotY, dotSize, dotSize);
        }

        private double ScoreForCircle(double circularity, double compactness, int corners, double convexity, double signatureVariance)
        {
            double score = 0;
            // Circularity should be very low for perfect circles
            score += (circularity < 0.05 ? 0.4 : 0.1);
            // Compactness is close to 1 for circles (π*r²/(2πr)² = 1/(4π) ≈ 0.08)
            score += (compactness > 0.9 ? 0.4 : compactness * 0.4 / 0.9);
            // Many corners in a circular approximation
            score += (corners >= 8 ? 0.15 : corners * 0.15 / 8);
            // High convexity
            score += (convexity > 0.95 ? 0.15 : convexity * 0.15 / 0.95);
            // Signature variance should be very low for circles
            score *= (signatureVariance < 0.05 ? 1.0 : 0.5);

            return Math.Min(1.0, score);
        }

        private double ScoreForRectangle(double circularity, double compactness, int corners, double convexity, double signatureVariance)
        {
            double score = 0;
            score += (circularity > 0.05 && circularity < 0.5 ? 0.2 : 0.1);
            score += (compactness > 0.6 && compactness < 0.85 ? 0.3 : 0.1);
            score += (corners == 4 ? 0.4 : 0.1);
            score += (convexity > 0.85 ? 0.15 : 0);
            return Math.Min(1.0, score);
        }

        private double ScoreForTriangle(double circularity, double compactness, int corners, double convexity, double signatureVariance)
        {
            double score = 0;

            // Increase weight for corner count check
            score += (corners == 3 ? 0.5 : 0);

            // Compactness for triangles should be around 0.43 for equilateral triangles
            score += (compactness > 0.3 && compactness < 0.6 ? 0.2 : 0.1);

            // Circularity for triangles
            score += (circularity > 0.15 && circularity < 0.5 ? 0.2 : 0.1);

            // Convexity should be high for a clean triangle
            score += (convexity > 0.9 ? 0.2 : convexity * 0.2 / 0.9);

            // Add angle check for triangles
            if (corners == 3 && simplified != null && simplified.Length == 3)
            {
                // Calculate internal angles
                double angle1 = CalculateAngle(simplified[0], simplified[1], simplified[2]);
                double angle2 = CalculateAngle(simplified[1], simplified[2], simplified[0]);
                double angle3 = CalculateAngle(simplified[2], simplified[0], simplified[1]);

                // Sum of angles in a triangle should be close to 180 degrees
                double angleSum = angle1 + angle2 + angle3;
                if (Math.Abs(angleSum - Math.PI) < 0.3) // Allow some error
                {
                    score += 0.2;
                }
            }

            return Math.Min(1.0, score);
        }

        private double CalculateAngle(Point p1, Point p2, Point p3)
        {
            // Calculate vectors
            double v1x = p1.X - p2.X;
            double v1y = p1.Y - p2.Y;
            double v2x = p3.X - p2.X;
            double v2y = p3.Y - p2.Y;

            // Calculate dot product
            double dot = v1x * v2x + v1y * v2y;

            // Calculate magnitudes
            double mag1 = Math.Sqrt(v1x * v1x + v1y * v1y);
            double mag2 = Math.Sqrt(v2x * v2x + v2y * v2y);

            // Calculate angle in radians
            double cosAngle = dot / (mag1 * mag2);

            // Clamp to avoid domain errors due to floating point precision
            cosAngle = Math.Max(-1.0, Math.Min(1.0, cosAngle));

            return Math.Acos(cosAngle);
        }

        private double ScoreForSquare(double circularity, double compactness, int corners, double convexity, double signatureVariance, double[] sideLengths)
        {
            double score = 0;

            if (corners == 4 && sideLengths != null)
            {
                double meanSideLength = sideLengths.Average();
                double variance = sideLengths.Select(s => Math.Pow(s - meanSideLength, 2)).Average();
                double stdDev = Math.Sqrt(variance);
                double sideRatio = stdDev / meanSideLength;

                // Check for right angles
                bool hasRightAngles = true;
                for (int i = 0; i < 4; i++)
                {
                    int prev = (i - 1 + 4) % 4;
                    int next = (i + 1) % 4;

                    // Calculate vectors for adjacent edges
                    double dx1 = simplified[next].X - simplified[i].X;
                    double dy1 = simplified[next].Y - simplified[i].Y;
                    double dx2 = simplified[prev].X - simplified[i].X;
                    double dy2 = simplified[prev].Y - simplified[i].Y;

                    // Calculate dot product
                    double dotProduct = dx1 * dx2 + dy1 * dy2;
                    double len1 = Math.Sqrt(dx1 * dx1 + dy1 * dy1);
                    double len2 = Math.Sqrt(dx2 * dx2 + dy2 * dy2);

                    // Normalize to get cosine of angle
                    double cosAngle = dotProduct / (len1 * len2);

                    // Check if close to 0 (90 degrees)
                    if (Math.Abs(cosAngle) > 0.15) // Allow up to ~8 degrees deviation
                    {
                        hasRightAngles = false;
                        break;
                    }
                }

                // Side lengths should be very similar for a square
                score += (sideRatio < 0.1 ? 0.4 : 0.1);

                // Compactness for a square is about 0.78 (area/perimeter²)
                score += (compactness > 0.7 && compactness < 0.85 ? 0.2 : 0.1);

                // Must have high convexity
                score += (convexity > 0.95 ? 0.2 : 0.1);

                // Strong bonus for right angles
                score += (hasRightAngles ? 0.3 : 0);

                // Circularity affects square detection - squares have moderate circularity
                score *= (circularity > 0.1 && circularity < 0.3 ? 1.0 : 0.7);
            }
            else
            {
                // If not 4 corners, very unlikely to be a square
                score = 0.1;
            }

            return Math.Min(1.0, score);
        }

        private double ScoreForPentagon(double circularity, double compactness, int corners, double convexity, double signatureVariance)
        {
            double score = 0;
            score += (circularity > 0.05 && circularity < 0.3 ? 0.2 : 0.1);
            score += (compactness > 0.75 && compactness < 0.95 ? 0.3 : 0.1);
            score += (corners == 5 ? 0.4 : 0.1);
            score += (convexity > 0.85 ? 0.15 : 0);
            return Math.Min(1.0, score);
        }

        private double ScoreForHexagon(double circularity, double compactness, int corners, double convexity, double signatureVariance)
        {
            double score = 0;
            score += (circularity > 0.05 && circularity < 0.25 ? 0.2 : 0.1);
            score += (compactness > 0.85 && compactness < 0.98 ? 0.3 : 0.1);
            score += (corners == 6 ? 0.4 : 0.1);
            score += (convexity > 0.85 ? 0.15 : 0);
            return Math.Min(1.0, score);
        }

        private double[] CalculateShapeSignature(Point[] contour, double centerX, double centerY, int sampleCount)
        {
            double[] signature = new double[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                double angle = (2 * Math.PI * i) / sampleCount;
                double maxRadius = 0;
                foreach (Point p in contour)
                {
                    double dx = p.X - centerX;
                    double dy = p.Y - centerY;
                    double pointAngle = Math.Atan2(dy, dx);
                    double angleDiff = NormalizeAngle(angle - pointAngle);
                    if (Math.Abs(angleDiff) < Math.PI / sampleCount)
                    {
                        double radius = Math.Sqrt(dx * dx + dy * dy);
                        maxRadius = Math.Max(maxRadius, radius);
                    }
                }
                signature[i] = maxRadius;
            }
            return signature;
        }

        private double NormalizeAngle(double angle)
        {
            while (angle > Math.PI) angle -= 2 * Math.PI;
            while (angle < -Math.PI) angle += 2 * Math.PI;
            return angle;
        }

        private double[] NormalizeSignature(double[] signature)
        {
            double mean = signature.Average();
            return signature.Select(s => s / mean).ToArray();
        }

        private double CalculateSignatureVariance(double[] normalizedSignature)
        {
            double mean = 1.0;
            return normalizedSignature.Select(s => (s - mean) * (s - mean)).Average();
        }

        private double CalculateConvexHullArea(Point[] contour)
        {
            Point[] hull = ComputeConvexHull(contour);
            return CalculateContourArea(hull);
        }

        private Point[] ComputeConvexHull(Point[] points)
        {
            if (points.Length <= 3) return points;
            Point p0 = points.OrderBy(p => p.Y).ThenBy(p => p.X).First();
            Point[] sortedPoints = points.OrderBy(p => Math.Atan2(p.Y - p0.Y, p.X - p0.X))
                                        .ThenBy(p => Math.Sqrt(Math.Pow(p.X - p0.X, 2) + Math.Pow(p.Y - p0.Y, 2)))
                                        .ToArray();
            List<Point> hull = new List<Point> { sortedPoints[0], sortedPoints[1] };
            for (int i = 2; i < sortedPoints.Length; i++)
            {
                while (hull.Count > 1 && !IsLeftTurn(hull[hull.Count - 2], hull[hull.Count - 1], sortedPoints[i]))
                    hull.RemoveAt(hull.Count - 1);
                hull.Add(sortedPoints[i]);
            }
            return hull.ToArray();
        }

        private bool IsLeftTurn(Point a, Point b, Point c)
        {
            return ((b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X)) > 0;
        }

        public enum ShapeType
        {
            Circle,
            Rectangle,
            Triangle,
            Square,
            Pentagon,
            Hexagon,
            Other
        }

        public class DetectedShape
        {
            public ShapeType Type { get; set; }
            public int CenterX { get; set; }
            public int CenterY { get; set; }
            public double Size { get; set; }
            public double Confidence { get; set; }
            public Dictionary<string, double> Metrics { get; set; }
        }

        private void btnDetectColors_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            // Create a deep copy of the original image to work with
            Bitmap imageCopy = new Bitmap(originalImage);

            // Detect dominant colors
            List<ColorInfo> dominantColors = DetectDominantColors(imageCopy, 5);

            // Display colors in the UI
            DisplayDetectedColors(dominantColors);

            // Visualize the color regions on the image
            VisualizeColorRegions(imageCopy, dominantColors);

            // Update the image in the picture box
            pictureBoxProcessed.Image = imageCopy;
        }

        // Represents information about a detected color
        public class ColorInfo
        {
            public Color Color { get; set; }
            public int Count { get; set; }
            public double Percentage { get; set; }
            public string HexValue { get; set; }
            public List<Point> Pixels { get; set; } = new List<Point>();
        }

        private List<ColorInfo> DetectDominantColors(Bitmap image, int maxColors)
        {
            // Dictionary to store color frequencies
            Dictionary<int, ColorInfo> colorFrequency = new Dictionary<int, ColorInfo>();
            int totalPixels = image.Width * image.Height;

            // Scan the image and count color occurrences
            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixelColor = image.GetPixel(x, y);

                    // Simplify colors to reduce the number of unique colors (color quantization)
                    int r = (pixelColor.R / 16) * 16;
                    int g = (pixelColor.G / 16) * 16;
                    int b = (pixelColor.B / 16) * 16;
                    Color quantizedColor = Color.FromArgb(r, g, b);

                    // Create a key from the RGB values
                    int colorKey = (r << 16) | (g << 8) | b;

                    if (!colorFrequency.ContainsKey(colorKey))
                    {
                        colorFrequency[colorKey] = new ColorInfo
                        {
                            Color = quantizedColor,
                            Count = 1,
                            HexValue = $"#{r:X2}{g:X2}{b:X2}"
                        };
                        colorFrequency[colorKey].Pixels.Add(new Point(x, y));
                    }
                    else
                    {
                        colorFrequency[colorKey].Count++;
                        // Store sample pixels (not all of them to save memory)
                        if (colorFrequency[colorKey].Pixels.Count < 100 && colorFrequency[colorKey].Count % 50 == 0)
                        {
                            colorFrequency[colorKey].Pixels.Add(new Point(x, y));
                        }
                    }
                }
            }

            // Calculate percentages and sort by frequency
            foreach (var info in colorFrequency.Values)
            {
                info.Percentage = (double)info.Count / totalPixels * 100;
            }

            // Get top colors
            return colorFrequency.Values
                .OrderByDescending(c => c.Count)
                .Take(maxColors)
                .ToList();
        }

        private void DisplayDetectedColors(List<ColorInfo> colors)
        {
            // Clear any existing items in a list or panel
            // Assuming you have a ListView named listViewColors
            ListView listViewColors = new ListView();

            // If the ListView doesn't exist, create it
            if (Controls.Find("listViewColors", true).Length == 0)
            {
                listViewColors = new ListView();
                listViewColors.Name = "listViewColors";
                listViewColors.View = View.Details;
                listViewColors.Location = new Point(listResults.Left, listResults.Bottom + 10);
                listViewColors.Size = new Size(listResults.Width, 150);
                listViewColors.Columns.Add("Color", 50);
                listViewColors.Columns.Add("RGB", 100);
                listViewColors.Columns.Add("Hex", 80);
                listViewColors.Columns.Add("Percentage", 80);
                Controls.Add(listViewColors);
            }
            else
            {
                listViewColors = (ListView)Controls.Find("listViewColors", true)[0];
                listViewColors.Items.Clear();
            }

            // Add color information to the list
            foreach (var colorInfo in colors)
            {
                ListViewItem item = new ListViewItem("");
                item.UseItemStyleForSubItems = false;
                item.SubItems[0].BackColor = colorInfo.Color;

                item.SubItems.Add($"{colorInfo.Color.R}, {colorInfo.Color.G}, {colorInfo.Color.B}");
                item.SubItems.Add(colorInfo.HexValue);
                item.SubItems.Add($"{colorInfo.Percentage:F2}%");

                listViewColors.Items.Add(item);
            }

            // Add color count label if it doesn't exist
            if (Controls.Find("labelColorCount", true).Length == 0)
            {
                Label labelColorCount = new Label();
                labelColorCount.Name = "labelColorCount";
                labelColorCount.Text = $"Detected {colors.Count} dominant colors";
                labelColorCount.Location = new Point(listViewColors.Left, listViewColors.Top - 20);
                labelColorCount.AutoSize = true;
                Controls.Add(labelColorCount);
            }
            else
            {
                Label labelColorCount = (Label)Controls.Find("labelColorCount", true)[0];
                labelColorCount.Text = $"Detected {colors.Count} dominant colors";
            }
        }

        private void VisualizeColorRegions(Bitmap image, List<ColorInfo> colors)
        {
            // Create graphics object to draw on the image
            using (Graphics g = Graphics.FromImage(image))
            {
                // Draw each color region with a border
                foreach (var colorInfo in colors)
                {
                    // Create a pen with contrasting color
                    Color contrastColor = GetContrastColor(colorInfo.Color);
                    using (Pen pen = new Pen(contrastColor, 2))
                    {
                        // Draw rectangles around sample pixels of this color
                        foreach (var pixel in colorInfo.Pixels.Take(10)) // Limit to 10 regions per color
                        {
                            // Define a region around this pixel
                            int regionSize = 20;
                            Rectangle rect = new Rectangle(
                                Math.Max(0, pixel.X - regionSize / 2),
                                Math.Max(0, pixel.Y - regionSize / 2),
                                regionSize,
                                regionSize);

                            // Make sure the rectangle stays within image boundaries
                            if (rect.Right > image.Width) rect.Width = image.Width - rect.X;
                            if (rect.Bottom > image.Height) rect.Height = image.Height - rect.Y;

                            // Draw the rectangle
                            g.DrawRectangle(pen, rect);

                            // Add a color label
                            using (Font font = new Font("Arial", 8))
                            using (Brush brush = new SolidBrush(contrastColor))
                            {
                                g.DrawString(colorInfo.HexValue, font, brush, rect.X, rect.Y - 15);
                            }
                        }
                    }
                }
            }
        }

        private Color GetContrastColor(Color color)
        {
            // Calculate luminance using standard formula
            double luminance = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;

            // Return black for light colors, white for dark colors
            return luminance > 0.5 ? Color.Black : Color.White;
        }

        private void btnDetect_Click(object sender, EventArgs e)
        {

        }

        private void listResults_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}