using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using WcfServiceLibrary1;

namespace Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                new Program().Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        void Run()
        {
            try
            {
                var binding = new NetTcpBinding();
                binding.MaxReceivedMessageSize = int.MaxValue;
                binding.ReceiveTimeout = TimeSpan.FromMinutes(3.5); // 3 minutes 30 seconds
                binding.SendTimeout = TimeSpan.FromMinutes(3.5);    // 3 minutes 30 seconds

                // Create the endpoint address
                var cndLogPort = Service1.ReadCnDLogPort();
                if (null == cndLogPort)
                {
                    Console.WriteLine("Error: Could not read the port number from the registry.");
                    return;
                }
                Console.WriteLine($"connecting to service on port {cndLogPort.Value}");
                var endpointAddress = new EndpointAddress($"net.tcp://127.0.0.1:{cndLogPort.Value}/myservice");

                // Create the channel factory
                using (var channelFactory = new ChannelFactory<IService1>(binding, endpointAddress))
                {
                    try
                    {
                        // Create the proxy
                        IService1 client = channelFactory.CreateChannel();

                        // Use the client
                        try
                        {
                            //string result = client.GetData(42);
                            string result = client.MyMethod(42);
                            Console.WriteLine($"Result: {result}");

                            // Close the channel when done
                            ((ICommunicationObject)client).Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error calling service: {ex.Message}");
                            ((ICommunicationObject)client).Abort();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error creating channel: {ex.Message}");
                    }
                }

                Console.WriteLine("Press <ENTER> to exit.");
                Console.ReadLine();
            }
            finally
            {
            }
        }
    }
}
