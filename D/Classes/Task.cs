using System;
using Enums;

namespace D.Classes
{
    public class Task
    {
        private string problem;
        private TypeTask type;
        public string Problem {  get { return problem; } set { problem = value; } }
        public TypeTask Type { get { return type; } set { type = value; } }
    }
}
