using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store
{
    internal class SimpleStore
    {
        private Dictionary<string, byte[]> _data;

        public SimpleStore()
        {
            _data = new Dictionary<string, byte[]>();
        }

        public void Set(string key, byte[] value)
        {
            if (_data.ContainsKey(key))
                _data[key] = value;
            else 
                _data.Add(key, value);
        }

        public byte[] Get(string key)
        {
            byte[] result = null;
            _data.TryGetValue(key, out result);
            return result;
        }

        public void Delete(string key)
        {
            _data.Remove(key);
        }
    }
}
