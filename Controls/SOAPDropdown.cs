using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPDropdown : SOAPControl
    {
        private int selectedIndex;
        private string[] options;
        private string defaultLabel;

        public SOAPDropdown(
            string windowId,
            string controlId,
            string[] options,
            int initialIndex,
            SOAPEventBus events,
            string defaultLabel = null)
            : base(windowId, controlId, events)
        {
            this.options = options;
            selectedIndex = initialIndex;
            this.defaultLabel = defaultLabel;
        }

        public override void Draw(ImGui gui)
        {
            int prev = selectedIndex;

            gui.Dropdown(
                ref selectedIndex,
                options,
                defaultLabel: defaultLabel);

            if (prev != selectedIndex)
            {
                events.Emit(new SOAPEvent(
                    windowId,
                    ControlId,
                    SOAPEventType.SelectionChanged,
                    selectedIndex));
            }
        }
    }
}
