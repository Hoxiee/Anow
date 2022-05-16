using System;

namespace CC.Console
{
    [AttributeUsage(AttributeTargets.Method)]
    public class RegisterCommandAttribute : Attribute
    {
        public string Name { get; }
        public string Help { get; set; }

        public RegisterCommandAttribute(string name)
        {
            Name = name;
        }
    }
}