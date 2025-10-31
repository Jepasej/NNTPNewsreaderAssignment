using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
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

namespace NNTPNewsreader
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SessionHandler _sh;
        private ObservableCollection<string> _newsgroups = new();
        private ObservableCollection<KeyValuePair<int, string>> _articles = new();
        private CancellationTokenSource _cancellationTokenSource;
        
        internal SessionHandler Sh 
        { get => _sh; set => _sh = value; }
        public ObservableCollection<string> Newsgroups 
        { get => _newsgroups; set => _newsgroups = value; }
        public ObservableCollection<KeyValuePair<int, string>> Articles 
        { get => _articles; set => _articles = value; }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            StartSession();
        }

        private void StartSession()
        {
            Sh = new SessionHandler();
            Sh.StartSession();
        }

        private async void Login(object sender, RoutedEventArgs e)
        {
            string username = tbUsername.Text;
            string password = tbPassword.Text;
            await Sh.AuthenticateUser(username, password);

            await PopulateNewsgroupsList();
        }

        private async void GetNewsgroupArticles(object sender, RoutedEventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();

            _cancellationTokenSource = new CancellationTokenSource();
            CancellationToken token = _cancellationTokenSource.Token;

            //Debug.WriteLine("GetNewsgroupArticles fired");
            string newsgroupname = NewsgroupsBox.SelectedItem.ToString();

            try
            {
                Articles.Clear();

                await foreach (KeyValuePair<int, string> topic in Sh.GetAllNewsgroupArticlesAsync(newsgroupname, token))
                {
                    Articles.Add(topic);
                }
            }
            catch(OperationCanceledException ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
        private async void GetArticleBody(object sender, SelectionChangedEventArgs e)
        {
            KeyValuePair<int, string> kvp = (KeyValuePair<int, string>)ArticlesBox.SelectedItem;
            //int selection = kvp.Key;
            //Debug.WriteLine(selection);
            //KeyValuePair<int,string> kvp1 = Articles.First(x => x.Value == selection);
            int articleNo = kvp.Key;
            ArticleBox.Text = await Sh.GetArticleBody(articleNo);
        }

        private async Task PopulateNewsgroupsList()
        {
            //slow
            //ObservableCollection<string> groups = await Sh.GetNewsgroupsAsync();

            //Newsgroups.Clear();
            //foreach (string group in groups)
            //{
            //    Newsgroups.Add(group);
            //}

            //fast
            Newsgroups.Clear();

            await foreach (string newsgroup in Sh.GetNewsGroupsOneByOneAsync())
            {
                Newsgroups.Add(newsgroup);
            }
        }

    }
}