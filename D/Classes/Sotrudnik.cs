using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using Enums;


namespace D.Classes
{
    public abstract class Sotrudnik
    {
        protected string name;
        protected string post;
        protected List<Sotrudnik> subordinates=new List<Sotrudnik>();
        protected Sotrudnik supervisor;
        public string Name { get { return name; } set { name = value; } }
        public string Post { get { return post; } set { post = value; } }
        public List<Sotrudnik> Subordinates { get { return subordinates; } set { subordinates = value; } }
        public Sotrudnik Supervisor { get { return supervisor; } set { supervisor = value; } }
        public virtual bool VziatTask(Task task)
        {
            return true;
        }
        public bool MySupervisor(Sotrudnik person)
        {
            return Supervisor == person;
        }
    }
    public class GeneralDirector: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return true;
        }
    }
    public class Director: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return task.Type == TypeTask.Menegmant; ;
        }
    }
    public class HeadDep: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return task.Type == TypeTask.Menegmant; ;
        }
    }
    public class ZamHeadDep: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return task.Type == TypeTask.Menegmant; ;
        }
    }
    public class Developer: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return task.Type == TypeTask.Development;
        }
    }
    public class Accountant: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return task.Type == TypeTask.Accountants;
        }
    }
    public class SystemAdmin: Sotrudnik
    {
        public override bool VziatTask(Task task)
        {
            return task.Type == TypeTask.Systems;
        }
    }

}
