using System;
using System.IO; // Stream 관련
using System.Collections.Generic; // 컬렉션 관련
using System.Text.Json;

namespace SerializingCollection
{
    class NameCard
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
    }
    
    class MainApp
    {
        static void Main(string[] args)
        {
            var fileName = "a.json";

            using (Stream ws = new FileStream(fileName, FileMode.Create))
            {
                // var list = new List<NameCard>(); 
                List<NameCard> list = new List<NameCard>();
                list.Add(new NameCard() { Name = "상무님", Phone = "010-123", Age = 1 });
                list.Add(new NameCard() { Name = "부장님", Phone = "010-456", Age = 2 });
                list.Add(new NameCard() { Name = "차장님", Phone = "010-789", Age = 3 });
                
                string jsonString = JsonSerializer.Serialize<List<NameCard>>(list);
                byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonString);
                ws.Write(jsonBytes, 0, jsonBytes.Length);
            }

            using (Stream rs = new FileStream(fileName, FileMode.Open))
            {
                byte[] jsonBytes = new byte[rs.Length];
                rs.Read(jsonBytes, 0, jsonBytes.Length);
                string jsonString = System.Text.Encoding.UTF8.GetString(jsonBytes);

                List<NameCard> list2 = JsonSerializer.Deserialize<List<NameCard>>(jsonString);

                foreach (NameCard nc in list2)
                {
                    Console.WriteLine($"{nc.Name}, {nc.Phone}, {nc.Age}");
                }
            }
        }
    }
}
