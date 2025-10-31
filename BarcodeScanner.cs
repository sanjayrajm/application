using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;

namespace EnterprisePOS
{
    public class BarcodeScanner : Form
    {
        private PictureBox pictureBox;
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private Timer timer;
        private Action<string> onBarcodeDetected;

        public BarcodeScanner(Action<string> onDetected)
        {
            onBarcodeDetected = onDetected;
            Width = 640; Height = 480;
            Text = "Barcode Scanner";
            FormClosing += BarcodeScanner_FormClosing;

            pictureBox = new PictureBox() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.StretchImage };
            Controls.Add(pictureBox);

            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count == 0)
            {
                MessageBox.Show("No webcam found");
                Close();
                return;
            }

            videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
            videoSource.NewFrame += VideoSource_NewFrame;
            videoSource.Start();

            timer = new Timer() { Interval = 500 };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();
                pictureBox.Image = bitmap;
            }
            catch { }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;
            try
            {
                var reader = new BarcodeReader();
                var result = reader.Decode((Bitmap)pictureBox.Image);
                if (result != null)
                {
                    onBarcodeDetected(result.Text);
                    Close();
                }
            }
            catch { }
        }

        private void BarcodeScanner_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource = null;
            }
            timer?.Stop();
        }
    }
}