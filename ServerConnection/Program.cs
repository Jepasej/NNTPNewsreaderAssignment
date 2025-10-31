using System.Net.Sockets;

namespace ServerConnection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string host = "news.sunsite.dk";
            const int port = 119;

            TcpClient tc = null;
            NetworkStream ns = null;
            StreamReader sr = null;

            try
            {
                tc = new();
                tc.Connect(host, port);

                ns = tc.GetStream();

                sr = new StreamReader(ns);

                string response = sr.ReadLine();
                Console.WriteLine(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Err0r: " + ex.Message);
            }
            finally
            {
                if (sr != null) sr.Close();
                if (ns != null) ns.Close();
                if (tc != null) tc.Close();
            }

            Console.Read();
        }
    }
}
