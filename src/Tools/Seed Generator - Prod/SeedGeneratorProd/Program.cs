using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SeedGeneratorProd
{
    class Program
    {
        static void Main(string[] args)
        {
            DirectoryInfo d = new DirectoryInfo(@"Files\Input");//Assuming Test is your Folder
            FileInfo[] Files = d.GetFiles("*.txt"); //Getting Text files
            foreach (FileInfo file in Files)
            {
                var text = File.ReadAllLines($"Files/Input/{file.Name}");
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
                string json = JsonConvert.SerializeObject(Attributes.ToArray());
                File.WriteAllText($"Files/{file.Name.Replace(".txt", ".json")}", json);
            }


        }
    }
}
