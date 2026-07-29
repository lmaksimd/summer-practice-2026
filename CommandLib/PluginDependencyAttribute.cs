using System;

namespace CommandLib
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class PluginDependencyAttribute : Attribute
    {
        public string DependencyTypeName { get; }

        public PluginDependencyAttribute(string dependencyTypeName)
        {
            DependencyTypeName = dependencyTypeName;
        }
    }
}