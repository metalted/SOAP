using Imui.Core;
using Imui.IO.UGUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SOAP
{
    public class SOAPImuiRunner : MonoBehaviour
    {
        private ImGui gui;
        private ImuiUnityGUIBackend backend;
        private bool init = false;

        public void Initialize()
        {
            if(init)
            {
                return;
            }

            // Find backend dynamically
            backend = FindObjectOfType<ImuiUnityGUIBackend>();

            if (backend == null)
            {
                Debug.LogError("[SOAP] ImuiUnityGUIBackend not found in scene");
                enabled = false;
                return;
            }

            gui = new ImGui(backend, backend);

            init = true;
        }

        private void OnDestroy()
        {
            gui?.Dispose();
        }

        private void Update()
        {
            if(!init)
            {
                return;
            }

            gui.BeginFrame();

            Plugin.Instance.Soap.WindowManager.Draw(gui);

            gui.EndFrame();
            gui.Render();
        }
    }
}
