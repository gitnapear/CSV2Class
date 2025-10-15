using System.Reflection;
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
using Microsoft.Win32;
using SNL;

namespace CSV2Class
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
#if DEBUG
        public bool bDebug = true;
#else
		public bool bDebug = false;
#endif
        public SNL.CSN_Asm Info = null;
        public SNL.CSN_Security security = null;
        public int RenderTier = 0;
        public string sDir = string.Empty;
        public Ccsv csv = null;
        public MainWindow()
        {
            InitializeComponent();
        }
        //================================================================
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Info = new CSN_Asm(Assembly.GetExecutingAssembly());
            security = new CSN_Security();
            sDir = security.sExeDirectory;
            //           MessageBox.Show("After Info and security");
            bool b = security.isAdministrator; string st;
            RenderTier = (RenderCapability.Tier >> 16);
            st = Info.sTitle + " ver " + Info.sVersion + ", for " + security.sUser +
              ", Render Tier " + RenderTier.ToString("D")
               + ", " + (Info.Is64 ? "64" : "32") + "-bit "
               + (bDebug ? " -Debug-" : "-Release-");
            Title = st;

        }
        //================================================================
        private void OnOpenCSV(object sender, RoutedEventArgs e)
        {
            string spath = string.Empty;
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            ofd.FilterIndex = 1;
            ofd.RestoreDirectory = true;
            
            if (ofd.ShowDialog() == true) csv = Ccsv.Readcav(ofd.FileName);
            if(csv== null) return;
            TB.Inlines.Clear();
            string[] sH = csv.Headers;
            for(int ix=0;ix<sH.Length;ix++)
            {
                TB.Inlines.Add(new Run(sH[ix] + "\n"));
            }

        }
        //=================================================================
        private void OnSaveAs(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "C# files (*.cs)|*.cs|All files (*.*)|*.*";
            sfd.FilterIndex = 1;
            sfd.Title = "Enter file name";
            sfd.AddExtension = true;
            if(sfd.ShowDialog()==false) return;
            if(csv==null)
            {
                MessageBox.Show("No CSV file has been opened");
                return;
            }
            if (csv.WriteClass(sfd.FileName))
                MessageBox.Show("Class file written to " + sfd.FileName);
            else
                MessageBox.Show("Error writing class file");
        }
        //================================================================
        private void OnExit(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}