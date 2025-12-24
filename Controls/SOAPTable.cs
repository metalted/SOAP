using System.Collections.Generic;
using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPTable : SOAPControl
    {
        private int columns;
        private List<SOAPControl> cells = new List<SOAPControl>();

        public SOAPTable(string windowId, string controlId, int columns, SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.columns = columns;
        }

        public SOAPTable AddCell(SOAPControl c) { cells.Add(c); return this; }

        public override void Draw(ImGui gui)
        {
            gui.BeginTable(columns);

            int col = 0;
            gui.TableNextRow();

            foreach (var cell in cells)
            {
                if (col == columns)
                {
                    col = 0;
                    gui.TableNextRow();
                }

                gui.TableNextColumn();
                cell.Draw(gui);
                col++;
            }

            gui.EndTable();
        }
    }
}
