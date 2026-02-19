using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace ffmpg
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string ofile = "";
        public string tfile = "";
        public string cfile = "";
        public int cleft = 15;
        public int ctop = 15;
        public string trimhour = "00";
        public string trimmin = "00";
        public string trimsec = "05";
        public string trimlen = "";
        public string indir = "C:\\.TRANSFER\\out\\20250225\\working\\00 - Start";
        public List<string> files = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            trimlen = $"{trimhour}:{trimmin}:{trimsec}";
        }

        public void GetFiles()
        {
            files = Directory.GetFiles(indir, "*.mp4", SearchOption.AllDirectories).ToList<string>();
        }

        public string GetTrimFileName(string origfile)
        {
            return $"{Path.GetDirectoryName(origfile)}\\{Path.GetFileNameWithoutExtension(origfile)}_TRIM.{Path.GetExtension(origfile)}";
        }

        public string GetCropFileName(string origfile)
        {
            return $"{Path.GetDirectoryName(origfile)}\\{Path.GetFileNameWithoutExtension(origfile)}_CROP_TRIM.{Path.GetExtension(origfile)}";
        }

        private void trim_Click(object sender, RoutedEventArgs e)
        {            
            GetFiles();
            var filecount = files.Count;
            var index = 0;
            var starttime = DateTime.Now;
            var currtime = DateTime.Now;
            var elapsed = new TimeSpan();
            foreach (var file in files)
            {
                index++;
                currtime = DateTime.Now;
                elapsed = currtime - starttime;
                Debug.WriteLine($"{index}/{filecount} Elapsed Time: {elapsed.Hours}:{elapsed.Minutes}:{elapsed.Seconds} {file}");
                var trimname = GetTrimFileName(file);
                var trimstring = $" -ss {trimlen} -i \"{file}\" \"{trimname}\"";
                var cmd = "ffmpeg.exe";
                var process = Process.Start(cmd, trimstring);
                process.WaitForExit();               
            }
        }

        private void crop_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}