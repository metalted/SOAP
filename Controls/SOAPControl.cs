using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public abstract class SOAPControl
    {
        public string ControlId { get; }

        protected readonly SOAPEventBus events;
        protected readonly string windowId;

        protected SOAPControl(
            string windowId,
            string controlId,
            SOAPEventBus events)
        {
            this.windowId = windowId;
            ControlId = controlId;
            this.events = events;
        }

        public abstract void Draw(ImGui gui);
    }
}
