using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Threading.Tasks;
using WcfServiceLibrary1;

namespace Server
{
    internal class Program
    {
        private ServiceHost serviceHost = null;

        static void Main(string[] args)
        {

            try
            {
                new Program().Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        void Run()
        {
            try
            {
                var randomPort = GetRandomUnusedPort();
                serviceHost = new ServiceHost(typeof(Service1), new Uri($"net.tcp://127.0.0.1:{randomPort}"));
                var bindings = new NetTcpBinding();
                System.ServiceModel.Channels.Binding iii = bindings;
                iii.ReceiveTimeout = new TimeSpan(0, 3, 30);
                iii.SendTimeout = new TimeSpan(0, 3, 30);
                bindings.MaxReceivedMessageSize = int.MaxValue;

                var behavior = serviceHost.Description.Behaviors.Find<ServiceDebugBehavior>();
                behavior.IncludeExceptionDetailInFaults = true;

                var serviceEndPoint = serviceHost.AddServiceEndpoint
                (
                    typeof(IService1),
                    bindings,
                    "myservice"
                );

                serviceHost.Open();
                Service1.WriteCnDLogPort(randomPort);
                Console.WriteLine($"Service is running on port {randomPort}. Press <ENTER> to stop.");
                Console.ReadLine();
                serviceHost.Close();
            }
            finally
            {
                Service1.WriteCnDLogPort(null);
            }
        }

        private static int GetRandomUnusedPort()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }
    }
}
