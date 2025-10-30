using System;

namespace Classes
{
    class Song
    {
        private string name;
        private string author;
        private Song prev;
        public string Name { get { return name; } set { name = value; } }
        public string Author { get { return author; } set { author = value; } }
        public Song Prev { get { return prev; } set { prev = value; } }
        public string Title(string name, string author)
        {
            return $"Название песни: {name}. Исполнитель: {author}.";
        }
        public override bool Equals(object obj)
        {
            if (obj is Song other)
            {
                return Name == other.Name && Author == other.Author;
            }
            return false;
        }
    }
}
