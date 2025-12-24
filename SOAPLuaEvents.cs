using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZeepSDK.Scripting;
using ZeepSDK.Scripting.ZUA;

namespace SOAP
{
    public class SOAPOnEvent : ILuaEvent
    {
        public string Name => "SOAP_OnEvent";

        private Action<SOAPEvent> _handler;

        public void Subscribe()
        {
            _handler = e =>
            {
                ScriptingApi.CallFunction(
                    Name,
                    e.WindowId,
                    e.ControlId,
                    e.Type.ToString(),
                    e.Value);
            };

            Plugin.Instance.Soap.EventBus.OnEvent += _handler;
        }

        public void Unsubscribe()
        {
            if (_handler != null)
            {
                Plugin.Instance.Soap.EventBus.OnEvent -= _handler;
                _handler = null;
            }
        }
    }
}
