using System.Net.Sockets;

namespace DisplayGroupsSpike
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string host = "news.sunsite.dk";
            const int port = 119;

            TcpClient tcpClient = null;
            NetworkStream networkStream = null;
            StreamReader streamReader = null;
            StreamWriter streamWriter = null;
            string crlf = "\r\n";

            try
            {
                tcpClient = new();
                tcpClient.Connect(host, port);

                networkStream = tcpClient.GetStream(); //den her henter data... eller forbinder den os til forbindelsen?

                streamReader = new StreamReader(networkStream);

                string response = streamReader.ReadLine();
                Console.Write("Server response: ");
                Console.WriteLine(response);

                streamWriter = new StreamWriter(networkStream);

                Console.Write("Enter username: ");
                string username = Console.ReadLine();


                string sendUsername = "authinfo user " + username;

                streamWriter.WriteLine(sendUsername);
                streamWriter.Flush();

                response = streamReader.ReadLine();
                Console.WriteLine(response);

                Console.Write("Enter password: ");
                string password = Console.ReadLine();

                string sendPassword = "authinfo pass " + password;

                streamWriter.WriteLine(sendPassword);
                streamWriter.Flush();

                response = streamReader.ReadLine();
                Console.WriteLine(response);

                string getAllGroups = "list";
                streamWriter.WriteLine(getAllGroups);
                streamWriter.Flush();
                while (true)
                {
                    response = streamReader.ReadLine();
                    Console.WriteLine(response);
                    if (response == ".")
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Err0r: " + ex.Message);
            }
            finally
            {
                if (streamWriter != null) streamWriter.Close();
                if (streamReader != null) streamReader.Close();
                if (networkStream != null) networkStream.Close();
                if (tcpClient != null) tcpClient.Close();
            }



            Console.Read();
        }
    }
}
