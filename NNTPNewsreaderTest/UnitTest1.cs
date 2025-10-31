using NNTPNewsreader;
using System.Net;
using System.Net.Sockets;


namespace NNTPNewsreaderTest
{
    public class UnitTest1
    {
        #region temporary!
        string user = "jepjak01@easv365.dk";
        string pass = "a6feb0";
        #endregion
        SessionHandler sessionHandler = new();
        NetworkStream networkStream = null;
        StreamReader streamReader = null;

        [Fact]
        public void TestConnection()
        {
            //arrange
            int success = 200;
            int actual;

            //act
            sessionHandler.ConnectToServerAsync();
            networkStream = sessionHandler.Tc.GetStream();
            streamReader = new StreamReader(networkStream);
            string response = streamReader.ReadLine();
            actual = Convert.ToInt32(response.Substring(0, 3));
            sessionHandler.EndSession();

            //assert
            Assert.Equal(actual, success);
        }

        [Fact]
        public void TestAuthentication()
        {
            //arrange
            int success = 2;
            int actual;

            //act
            sessionHandler.ConnectToServerAsync();
            sessionHandler.AuthenticateUser(user, pass);
            networkStream = sessionHandler.Tc.GetStream();
            streamReader = new StreamReader(networkStream);
            string response = streamReader.ReadLine();
            actual = Convert.ToInt32(response.Substring(0, 1));
            sessionHandler.EndSession();

            //assert
            Assert.Equal(actual, success);
        }

        [Fact]
        public void TestReturnGroups()
        {
            //arrange
            int success = 2;
            int actual;

            //act
            sessionHandler.ConnectToServerAsync();
            sessionHandler.AuthenticateUser(user, pass);
            networkStream = sessionHandler.Tc.GetStream();
            streamReader = new StreamReader(networkStream);
            string response = sessionHandler.GetNewsgroups();
            actual = Convert.ToInt32(response.Substring(0, 1));
            sessionHandler.EndSession();

            //assert
            Assert.Equal(actual, success);
        }
    }
}
