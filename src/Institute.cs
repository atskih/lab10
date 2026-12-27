using System;

namespace UniversityLab
{
    public sealed class Institute
    {
        private readonly string name;
        private readonly string address;

        public Institute(string name, string address)
        {
            this.name = name;
            this.address = address;
        }

        public string Name()
        {
            return name;
        }

        public string Describe()
        {
            return string.Format("{0}, адрес: {1}", name, address);
        }
    }
}
