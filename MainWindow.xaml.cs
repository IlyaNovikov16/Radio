using System;
using System.Windows;
using NAudio.Wave;

namespace InternetRadio
{
    public partial class MainWindow : Window
    {
        // URL радиостанции (поток MP3)
        private const string RadioUrl = "https://choco.hostingradio.ru:10010/fm";

        private WaveOutEvent? _waveOut;
        private MediaFoundationReader? _reader;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Если уже играет – остановим и пересоздадим (простой способ)
                StopPlayback();

                // Создаём читатель потока по URL
                _reader = new MediaFoundationReader(RadioUrl);
                _waveOut = new WaveOutEvent();
                _waveOut.Init(_reader);
                _waveOut.Play();

                StatusText.Text = "Играет...";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка воспроизведения:\n{ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                StopPlayback();
                StatusText.Text = "Ошибка";
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            StopPlayback();
            StatusText.Text = "Остановлено";
        }

        private void StopPlayback()
        {
            if (_waveOut != null)
            {
                _waveOut.Stop();
                _waveOut.Dispose();
                _waveOut = null;
            }
            if (_reader != null)
            {
                _reader.Dispose();
                _reader = null;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            // Гарантированно освобождаем ресурсы при закрытии окна
            StopPlayback();
            base.OnClosed(e);
        }
    }
}