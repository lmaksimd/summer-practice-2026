using System;
using CommandLib;

namespace PluginSecond
{
    [PluginLoad]
    [PluginDependency("InitCommand")]
    public class DataProcessCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("[PluginSecond] DataProcessCommand выполнена: Обработка данных начата.");
        }
    }
}