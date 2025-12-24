using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZeepSDK.Scripting.ZUA;

namespace SOAP
{
    public class SOAPLoadWindowFunction : ILuaFunction
    {
        public string Namespace => "SOAP";
        public string Name => "LoadWindow";

        public Delegate CreateFunction()
        {
            return new Action<Table>(Implementation);
        }

        private void Implementation(Table windowTable)
        {
            var window = SOAPUtils.BuildWindowFromTable(windowTable, Plugin.Instance.Soap.EventBus);

            // Start closed by default
            window.Open = false;

            Plugin.Instance.Soap.WindowManager.Add(window);
        }
    }

    public class SOAPOpenWindowFunction : ILuaFunction
    {
        public string Namespace => "SOAP";
        public string Name => "Open";

        public Delegate CreateFunction()
        {
            return new Action<string>(Implementation);
        }

        private void Implementation(string windowId)
        {
            var window = Plugin.Instance.Soap.WindowManager.Get(windowId);
            if (window != null)
                window.Open = true;
        }
    }

    public class SOAPCloseWindowFunction : ILuaFunction
    {
        public string Namespace => "SOAP";
        public string Name => "Close";

        public Delegate CreateFunction()
        {
            return new Action<string>(Implementation);
        }

        private void Implementation(string windowId)
        {
            var window = Plugin.Instance.Soap.WindowManager.Get(windowId);
            if (window != null)
                window.Open = false;
        }
    }

    public class SOAPToggleWindowFunction : ILuaFunction
    {
        public string Namespace => "SOAP";
        public string Name => "Toggle";

        public Delegate CreateFunction()
        {
            return new Action<string>(Implementation);
        }

        private void Implementation(string windowId)
        {
            var window = Plugin.Instance.Soap.WindowManager.Get(windowId);
            if (window != null)
                window.Open = !window.Open;
        }
    }

    public class SOAPRemoveWindowFunction : ILuaFunction
    {
        public string Namespace => "SOAP";

        public string Name => "Remove";

        public Delegate CreateFunction()
        {
            return new Action<string>(Implementation);
        }

        private void Implementation(string windowId)
        {
            if (string.IsNullOrEmpty(windowId))
                return;

            Plugin.Instance.Soap.WindowManager.Remove(windowId);
        }
    }
}
