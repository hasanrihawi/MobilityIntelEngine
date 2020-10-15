using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace SeedGeneratorProd
{
    class Program
    {
        static void Main(string[] args)
        {
            //DirectoryInfo d = new DirectoryInfo(@"Files\Input");//Assuming Test is your Folder
            //FileInfo[] Files = d.GetFiles("*.txt"); //Getting Text files
            //foreach (FileInfo file in Files)
            //{
            //    List<Attribute> Attributes = NewMethod(file.Name);
            //    string json = JsonConvert.SerializeObject(Attributes.ToArray());
            //    File.WriteAllText($"Files/{file.Name.Replace(".txt", ".json")}", json);
            //}


            StringBuilder productsBuilder = new StringBuilder();
            var brands = ReadStringFile("Brand.txt");



        }

        private static List<Attribute> ReadStringFile(string fileName)
        {
            var text = File.ReadAllLines($"Files/Input/{fileName}");
            List<Attribute> Attributes = new List<Attribute>();
            foreach (var line in text)
            {
                var values = line.Split('	');
                Attributes.Add(new Attribute()
                {
                    Sort = values[0],
                    Name = values[1],
                });
            }

            return Attributes;
        }
    }
}
