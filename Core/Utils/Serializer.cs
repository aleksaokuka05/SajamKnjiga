using System;
using System.Collections.Generic;
using System.Text;
using Core.Interfaces;

namespace Core.Utils
{
    // Izvor: OISISI, Vezbe 3, SerializationExample/Serializer.cs
    public class Serializer<T> where T : ISerializable, new()
    {

        private const char Delimiter = '|';

        public string ToCSV(List<T> objects)
        {
            StringBuilder sb = new StringBuilder();

            foreach (ISerializable obj in objects)
            {
                string line = string.Join(Delimiter.ToString(), obj.ToCSV());
                sb.AppendLine(line);
            }

            return sb.ToString();
        }

        public List<T> FromCSV(IEnumerable<string> lines)
        {
            List<T> objects = new List<T>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                string[] csvValues = line.Split(Delimiter);

                T obj = new T();

                obj.FromCSV(csvValues);

                objects.Add(obj);
            }

            return objects;
        }




    }
}
