using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace NNTPNewsreader
{
    public class SessionHandler
    {
        private const string _host = "news.sunsite.dk";
        private const int _port = 119;

        private SemaphoreSlim _lock = new SemaphoreSlim(1,1);
        private TcpClient _tc = null;
        private NetworkStream _ns = null;
        private StreamReader _sr = null;
        private StreamWriter _sw = null;

        public static string Host => _host;
        public static int Port => _port;
        public TcpClient Tc { get => _tc; set => _tc = value; }
        public NetworkStream Ns { get => _ns; set => _ns = value; }
        public StreamReader Sr { get => _sr; set => _sr = value; }
        public StreamWriter Sw { get => _sw; set => _sw = value; }

        public void StartSession()
        {
            ConnectToServerAsync();
        }

        public void EndSession()
        {
            if (Sw != null) Sw.Close();
            if (Sr != null) Sr.Close();
            if (Ns != null) Ns.Close();
            if (Tc != null) Tc.Close();
        }

        public async Task ConnectToServerAsync()
        {
            Tc = new();
            await Tc.ConnectAsync(Host, Port);
            Ns = Tc.GetStream();
            Sw = new(Ns) { AutoFlush = true };
            Sr = new(Ns);
            string? response = await Sr.ReadLineAsync();
            Debug.WriteLine(response);
        }

        public async Task AuthenticateUser(string username, string password)
        {
            await Sw.WriteLineAsync("authinfo user " + username);
            //Sw.Flush();
            string? response = Sr.ReadLine();
            Debug.WriteLine(response);

            await Sw.WriteLineAsync("authinfo pass " + password);
            //Sw.Flush();
            response = await Sr.ReadLineAsync();
            Debug.WriteLine(response);
        }

        public async Task<ObservableCollection<string>> GetNewsgroupsAsync()
        {
            await Sw.WriteLineAsync("list");
            //Sw.Flush();
            ObservableCollection<string> response = new();
            await Sr.ReadLineAsync();
            //to remove
            //Debug.WriteLine("at GetNewsgroups loop");
            while(true)
            {
                string? next = await Sr.ReadLineAsync();
                string[] nextSplit = next.Split(" ");
                string newsgroup = nextSplit[0];
                if (newsgroup == ".")
                {
                    break;
                }
                response.Add(newsgroup);
            }
            //to remove
            //Debug.WriteLine("after GetNewsgroups loop");
            return response;
        }

        public async IAsyncEnumerable<string> GetNewsGroupsOneByOneAsync([CallerMemberName] string caller = null)
        {
            await Sw.WriteLineAsync("list");

            await Sr.ReadLineAsync();

            while(true)
            {
                string? nextLine = await Sr.ReadLineAsync();

                if(nextLine == ".")
                {
                    break;
                }

                string? newsgroup = nextLine?.Split(" ")[0];

                yield return newsgroup;
            }
        }

        public async IAsyncEnumerable<KeyValuePair<int, string>> GetAllNewsgroupArticlesAsync(string newsgroupname, CancellationToken token)
        {
            await _lock.WaitAsync(token);
            try
            {

                await Sw.WriteLineAsync("listgroup " + newsgroupname);
                await Sr.ReadLineAsync();

                List<int> articleIds = new List<int>();

                while (true)
                {
                    string articleid = await Sr.ReadLineAsync();

                    if (articleid == ".")
                    {
                        break;
                    }
                    articleIds.Add(Convert.ToInt32(articleid));
                }

                foreach (int id in articleIds)
                {
                    token.ThrowIfCancellationRequested();
                    await Sw.WriteLineAsync("xover " + id);
                    await Sr.ReadLineAsync();
                    string xover = await Sr.ReadLineAsync();
                    await Sr.ReadLineAsync();
                    //Debug.WriteLine(xover);
                    string[] xoverAsArray = xover.Split("\t");
                    string topic = xoverAsArray[1];

                    yield return new KeyValuePair<int, string>(id, topic);
                }
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<string> GetArticleBody(int articleNo)
        {
            await _lock.WaitAsync();
            try
            {
                await Sw.WriteLineAsync("body " + articleNo);
                string body = await Sr.ReadLineAsync();
                return body;
            }
            finally
            {
                _lock.Release();
            }
        }
    }
}
