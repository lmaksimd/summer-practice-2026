using System;
using CommandLib;

namespace PluginFirst
{
    [PluginLoad]
    public class InitCommand : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("[PluginFirst] InitCommand выполнена: Базовая система инициализирована.");
        }
    }
}