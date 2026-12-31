using System;
using System.IO;
using System.Xml.Serialization;

namespace ConsoleApplication11
{
    class Program
    {
        static void Main(string[] args)
        {
            
            XmlSerializer serializer =
                new XmlSerializer(typeof(customer));

            
            TextReader reader = new StreamReader(
                @"C:\Users\kitti\OneDrive\Documents\SOA\Dom4j\customer-jaxb.xml"
            );

            
            customer po = (customer)serializer.Deserialize(reader);

            
            Console.WriteLine(po.name);

            
            foreach (phoneNumber p in po.phonenumber)
            {
                Console.WriteLine(p.number);
            }

            reader.Close();

            Console.ReadLine();
        }
    }
}